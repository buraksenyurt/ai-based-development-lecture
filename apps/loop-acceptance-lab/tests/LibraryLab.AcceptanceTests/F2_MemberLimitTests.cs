using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F2 - Üye tipine göre limit ve süre (SPEC.md, 3. madde).</summary>
public class F2_MemberLimitTests
{
    [Fact]
    public void Standard_member_cannot_have_more_than_3_active_loans()
    {
        var library = Create();
        library.Borrow(Ayse, Ddd, Day0);
        library.Borrow(Ayse, Refactoring, Day0);
        library.Borrow(Ayse, Pragmatic, Day0);

        Assert.Throws<LoanLimitExceededException>(() => library.Borrow(Ayse, Sicp, Day0));
        Assert.Equal(1, library.AvailableCopies(Sicp));
    }

    [Fact]
    public void Premium_member_can_have_5_active_loans()
    {
        var library = Create();
        library.Borrow(Cem, Clean, Day0);
        library.Borrow(Cem, Ddd, Day0);
        library.Borrow(Cem, Refactoring, Day0);
        library.Borrow(Cem, Pragmatic, Day0);
        library.Borrow(Cem, Sicp, Day0);

        Assert.Equal(5, library.ActiveLoansOf(Cem).Count);
        Assert.Throws<LoanLimitExceededException>(() => library.Borrow(Cem, Gof, Day0));
    }

    [Fact]
    public void Premium_member_loan_is_due_in_21_days()
    {
        var library = Create();

        var loan = library.Borrow(Cem, Ddd, Day0);

        Assert.Equal(new DateOnly(2026, 3, 23), loan.DueDate);
    }

    [Fact]
    public void Member_cannot_borrow_a_second_copy_of_the_same_book()
    {
        var library = Create();
        library.Borrow(Ayse, Clean, Day0);

        Assert.Throws<DuplicateLoanException>(() => library.Borrow(Ayse, Clean, Day0));
        Assert.Equal(1, library.AvailableCopies(Clean));
    }
}
