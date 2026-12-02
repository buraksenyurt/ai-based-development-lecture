namespace LibraryLab.Domain;

/// <summary>
/// Okul kütüphanesinde ödünç alma, iade, süre uzatma ve rezervasyon kurallarını uygulayan servis.
/// Kurallar SPEC.md'de, kabul ölçütleri tests/LibraryLab.AcceptanceTests altında tanımlıdır.
/// Tarih bağımlılığını önlemek için "bugün" her işlemde parametre olarak verilir.
/// </summary>
public sealed class LibraryService
{
    private readonly Dictionary<string, Book> _books = new();
    private readonly Dictionary<string, Member> _members = new();
    private readonly List<Loan> _loans = new();

    // --- F0: Katalog ve üyeler (tamamlandı) ----------------------------------

    public void AddBook(string isbn, string title, int copies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfLessThan(copies, 1);

        _books[isbn] = new Book(isbn, title, copies);
    }

    public Book? FindBook(string isbn) => _books.GetValueOrDefault(isbn);

    public void RegisterMember(string memberId, string name, MemberType type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(memberId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _members[memberId] = new Member(memberId, name, type);
    }

    public Member? FindMember(string memberId) => _members.GetValueOrDefault(memberId);

    // --- F1..F5: Döngünün dolduracağı davranışlar -----------------------------

    /// <summary>Kitabın şu an ödünç verilebilecek kopya sayısı.</summary>
    public int AvailableCopies(string isbn) => throw new NotImplementedException();

    /// <summary>Üyenin henüz iade etmediği ödünçleri.</summary>
    public IReadOnlyList<Loan> ActiveLoansOf(string memberId) => throw new NotImplementedException();

    public Loan Borrow(string memberId, string isbn, DateOnly today) => throw new NotImplementedException();

    public ReturnReceipt Return(Guid loanId, DateOnly today) => throw new NotImplementedException();

    public Loan Renew(Guid loanId, DateOnly today) => throw new NotImplementedException();

    /// <summary>Kitabı rezerve eder ve üyenin kuyruktaki sırasını (1'den başlar) döner.</summary>
    public int Reserve(string memberId, string isbn) => throw new NotImplementedException();
}
