using Dapper;
using Npgsql;
using Testcontainers.PostgreSql;

namespace DeppoApp.Data.IntegrationTests;

/*
    Testcontainers ile gerçek bir PostgreSQL örneği için kullandığımız Fixture sınıfı.

    Bu fixture, test sınıfı çalışmaya başlamadan önce Docker üzerinde geçici bir PostgreSQL
    container'ı başlatır, products tablosunu oluşturur ve testler bittiğinde container'ı siler.

    Testler mock kullanmak yerine gerçek veritabanı motoruyla çalışır.
    Böylece SQL sözdizimi, tip dönüşümleri ve ON CONFLICT gibi veritabanına özgü davranışlar da test edilir.
    Her test çalıştırması temiz bir veritabanıyla başlar. 
    Geliştiricinin makinesindeki ya da ortak bir test sunucusundaki verilere bağımlılık oluşmaz.
    Önemli not: Testleri koşturabilmek için makinede Docker'ın çalışıyor olması gerekir.
*/
public sealed class PostgresFixture : IAsyncLifetime
{
    private const string CreateProductsTable = """
        CREATE TABLE IF NOT EXISTS products (
            product_id  UUID PRIMARY KEY,
            title       TEXT NOT NULL,
            unit_price  NUMERIC(18, 2) NOT NULL,
            stock_count INTEGER NOT NULL
        );
        """;

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.ExecuteAsync(CreateProductsTable);
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}
