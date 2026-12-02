using LibraryLab.Domain;
using static LibraryLab.AcceptanceTests.TestLibrary;

namespace LibraryLab.AcceptanceTests;

/// <summary>F5 - Rezervasyon kuyruğu (SPEC.md, 6. madde).</summary>
public class F5_ReservationTests
{
    [Fact]
    public void Book_with_available_copy_cannot_be_reserved()
    {
        var library = Create();

        Assert.Throws<ReservationNotAllowedException>(() => library.Reserve(Ayse, Ddd));
    }

    [Fact]
    public void Reservations_form_a_queue()
    {
        var library = Create();
        library.Borrow(Ayse, Ddd, Day0);

        Assert.Equal(1, library.Reserve(Burak, Ddd));
        Assert.Equal(2, library.Reserve(Cem, Ddd));
    }

    [Fact]
    public void Member_cannot_reserve_a_book_they_currently_hold()
    {
        var library = Create();
        library.Borrow(Ayse, Ddd, Day0);

        Assert.Throws<ReservationNotAllowedException>(() => library.Reserve(Ayse, Ddd));
    }

    [Fact]
    public void Returned_copy_is_held_for_the_first_member_in_the_queue()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);
        library.Reserve(Burak, Ddd);

        library.Return(loan.Id, Day0.AddDays(5));

        Assert.Equal(0, library.AvailableCopies(Ddd));
        Assert.Throws<BookUnavailableException>(() => library.Borrow(Cem, Ddd, Day0.AddDays(5)));
    }

    [Fact]
    public void First_member_in_the_queue_can_borrow_the_held_copy()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);
        library.Reserve(Burak, Ddd);
        library.Return(loan.Id, Day0.AddDays(5));

        var next = library.Borrow(Burak, Ddd, Day0.AddDays(6));

        Assert.True(next.IsActive);
        Assert.Equal(Burak, next.MemberId);
    }

    [Fact]
    public void Loan_with_a_waiting_reservation_cannot_be_renewed()
    {
        var library = Create();
        var loan = library.Borrow(Ayse, Ddd, Day0);
        library.Reserve(Burak, Ddd);

        Assert.Throws<RenewalNotAllowedException>(() => library.Renew(loan.Id, Day0.AddDays(1)));
    }
}
