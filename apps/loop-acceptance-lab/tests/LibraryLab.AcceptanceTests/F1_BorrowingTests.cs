using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F1 - Ödünç alma (SPEC.md, 2. madde).</summary>
public class F1_BorrowingTests
{
    [Fact]
    public void Borrow_creates_active_loan_due_in_14_days_for_standard_member()
    {
        var library = Create();

        var loan = library.Borrow(Ayse, Ddd, Day0);

        Assert.True(loan.IsActive);
        Assert.Equal(Ayse, loan.MemberId);
        Assert.Equal(Day0, loan.BorrowedOn);
        Assert.Equal(new DateOnly(2026, 3, 16), loan.DueDate);
        Assert.Single(library.ActiveLoansOf(Ayse));
    }

    [Fact]
    public void Borrow_decreases_available_copies()
    {
        var library = Create();
        Assert.Equal(2, library.AvailableCopies(Clean));

        library.Borrow(Ayse, Clean, Day0);

        Assert.Equal(1, library.AvailableCopies(Clean));
    }

    [Fact]
    public void Borrow_without_available_copy_throws_BookUnavailable()
    {
        var library = Create();
        library.Borrow(Ayse, Ddd, Day0);

        Assert.Throws<BookUnavailableException>(() => library.Borrow(Burak, Ddd, Day0));
    }

    [Fact]
    public void Borrow_by_unknown_member_throws_MemberNotFound()
    {
        var library = Create();

        Assert.Throws<MemberNotFoundException>(() => library.Borrow("M-404", Ddd, Day0));
    }

    [Fact]
    public void Borrow_of_unknown_book_throws_BookNotFound()
    {
        var library = Create();

        Assert.Throws<BookNotFoundException>(() => library.Borrow(Ayse, Missing, Day0));
    }
}
