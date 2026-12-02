using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F0 - Katalog ve üyeler. Başlangıçta yeşil; döngü boyunca kırılmamalı.</summary>
public class F0_CatalogTests
{
    [Fact]
    public void Added_book_can_be_found_by_isbn()
    {
        var library = Create();

        var book = library.FindBook(Ddd);

        Assert.NotNull(book);
        Assert.Equal("Domain-Driven Design", book.Title);
        Assert.Equal(1, book.TotalCopies);
    }

    [Fact]
    public void Book_must_have_at_least_one_copy()
    {
        var library = new LibraryService();

        Assert.Throws<ArgumentOutOfRangeException>(() => library.AddBook("978-1", "Boş Kitap", 0));
    }

    [Fact]
    public void Registered_member_keeps_its_type()
    {
        var library = Create();

        Assert.Equal(MemberType.Premium, library.FindMember(Cem)!.Type);
        Assert.Null(library.FindMember("M-404"));
    }
}
