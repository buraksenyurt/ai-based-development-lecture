using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F3 - İade ve gecikme ücreti (SPEC.md, 4. madde).</summary>
public class F3_ReturnTests
{
    [Fact]
    public void Return_on_due_date_has_no_fee()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        var receipt = library.Return(loan.Id, loan.DueDate);

        Assert.Equal(loan.Id, receipt.LoanId);
        Assert.Equal(0, receipt.LateDays);
        Assert.Equal(0m, receipt.LateFee);
        Assert.False(loan.IsActive);
        Assert.Equal(loan.DueDate, loan.ReturnedOn);
    }

    [Fact]
    public void Return_makes_the_copy_available_again()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        library.Return(loan.Id, Day0.AddDays(3));

        Assert.Equal(1, library.AvailableCopies(Ddd));
        Assert.Empty(library.ActiveLoansOf(Ayse));
    }

    [Fact]
    public void Late_return_costs_2_50_per_day()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        var receipt = library.Return(loan.Id, loan.DueDate.AddDays(4));

        Assert.Equal(4, receipt.LateDays);
        Assert.Equal(10.00m, receipt.LateFee);
    }

    [Fact]
    public void Late_fee_is_capped_at_50()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        var receipt = library.Return(loan.Id, loan.DueDate.AddDays(30));

        Assert.Equal(30, receipt.LateDays);
        Assert.Equal(50.00m, receipt.LateFee);
    }

    [Fact]
    public void Returning_the_same_loan_twice_throws_LoanNotFound()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);
        library.Return(loan.Id, Day0.AddDays(1));

        Assert.Throws<LoanNotFoundException>(() => library.Return(loan.Id, Day0.AddDays(2)));
    }

    [Fact]
    public void Returned_loan_no_longer_counts_towards_the_limit()
    {
        var library = Create();
        var first = library.Borrow(Ayse, Ddd, Day0);
        library.Borrow(Ayse, Refactoring, Day0);
        library.Borrow(Ayse, Pragmatic, Day0);

        library.Return(first.Id, Day0.AddDays(1));
        var fourth = library.Borrow(Ayse, Sicp, Day0.AddDays(1));

        Assert.True(fourth.IsActive);
        Assert.Equal(3, library.ActiveLoansOf(Ayse).Count);
    }
}
