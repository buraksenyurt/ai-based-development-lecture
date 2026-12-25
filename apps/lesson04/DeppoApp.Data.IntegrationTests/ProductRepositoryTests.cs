using Dapper;
using DeppoApp.Domain;
using Npgsql;

namespace DeppoApp.Data.IntegrationTests;

/*
    ProductRepository sınıfı için entegrasyon testlerini içerir.

    ProductServiceTests sınıfındaki testler repository'yi Moq ile taklit ettiği için
    aslında tipik birer birim testidir. Buradaki testler ise ProductRepository'nin gerçek bir
    PostgreSQL veritabanına doğru şekilde yazıp yazmadığını doğrular.

    Trait niteliği sayesinde Docker gerektiren bu testler ayrı bir sekansta çalıştırılabilir.

    dotnet test --filter "Category=Integration"
    dotnet test --filter "Category!=Integration"
*/
[Trait("Category", "Integration")]
public class ProductRepositoryTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    private readonly ProductRepository _sut = new(fixture.ConnectionString);

    [Fact]
    public void Save_NewProduct_ShouldInsertRowAndReturnId()
    {
        // Arrange
        var product = new Product(Guid.NewGuid(), "Mekanik Klavye", 2499.90M);
        product.IncreaseStock(15);

        // Act
        var returnedId = _sut.Save(product);

        // Assert
        Assert.Equal(product.ProductId, returnedId);

        var row = GetRow(product.ProductId);
        Assert.NotNull(row);
        Assert.Equal("Mekanik Klavye", row.Title);
        Assert.Equal(2499.90M, row.UnitPrice);
        Assert.Equal(15, row.StockCount);
    }

    [Fact]
    public void Save_ExistingProduct_ShouldUpdateRowInsteadOfInsertingDuplicate()
    {
        // Arrange
        // Aynı ProductId ile ikinci kez kayıt yapıldığında ON CONFLICT ... DO UPDATE ifadesinin
        // yeni bir satır eklemek yerine mevcut satırı güncellemesi beklenir (upsert).
        var productId = Guid.NewGuid();

        var original = new Product(productId, "Oyuncu Faresi", 899.00M);
        original.IncreaseStock(5);
        _sut.Save(original);

        var updated = new Product(productId, "Kablosuz Oyuncu Faresi", 1099.00M);
        updated.IncreaseStock(8);

        // Act
        _sut.Save(updated);

        // Assert
        Assert.Equal(1L, CountRows(productId));

        var row = GetRow(productId);
        Assert.NotNull(row);
        Assert.Equal("Kablosuz Oyuncu Faresi", row.Title);
        Assert.Equal(1099.00M, row.UnitPrice);
        Assert.Equal(8, row.StockCount);
    }

    private ProductRow? GetRow(Guid productId)
    {
        using var connection = new NpgsqlConnection(fixture.ConnectionString);
        return connection.QuerySingleOrDefault<ProductRow>(
            """
            SELECT title AS Title, unit_price AS UnitPrice, stock_count AS StockCount
            FROM products
            WHERE product_id = @productId
            """,
            new { productId });
    }

    private long CountRows(Guid productId)
    {
        using var connection = new NpgsqlConnection(fixture.ConnectionString);
        return connection.ExecuteScalar<long>(
            "SELECT COUNT(*) FROM products WHERE product_id = @productId",
            new { productId });
    }

    private sealed class ProductRow
    {
        public string Title { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockCount { get; set; }
    }
}
