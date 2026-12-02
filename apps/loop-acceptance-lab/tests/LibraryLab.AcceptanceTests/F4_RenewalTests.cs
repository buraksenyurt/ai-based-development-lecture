using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F4 - Süre uzatma (SPEC.md, 5. madde).</summary>
public class F4_RenewalTests
{
    [Fact]
    public void Renewal_extends_the_due_date_by_one_loan_period()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);          // son iade: 16 Mart

        var renewed = library.Renew(loan.Id, new DateOnly(2026, 3, 10));

        Assert.Equal(new DateOnly(2026, 3, 24), renewed.DueDate);
    }

    [Fact]
    public void Renewal_increments_the_renewal_count()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        library.Renew(loan.Id, Day0.AddDays(1));

        Assert.Equal(1, loan.RenewalCount);
    }

    [Fact]
    public void Loan_can_be_renewed_at_most_twice()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);
        library.Renew(loan.Id, Day0.AddDays(1));
        library.Renew(loan.Id, Day0.AddDays(2));

        Assert.Throws<RenewalNotAllowedException>(() => library.Renew(loan.Id, Day0.AddDays(3)));
        Assert.Equal(2, loan.RenewalCount);
    }

    [Fact]
    public void Overdue_loan_cannot_be_renewed()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);

        Assert.Throws<RenewalNotAllowedException>(() => library.Renew(loan.Id, loan.DueDate.AddDays(1)));
    }
}
