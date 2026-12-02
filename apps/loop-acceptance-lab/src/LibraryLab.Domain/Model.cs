namespace LibraryLab.Domain;

/// <summary>Üye tipi. Ödünç süresi ve aktif ödünç limiti üye tipine göre değişir (bkz. SPEC.md).</summary>
public enum MemberType
{
    Standard,
    Premium
}

/// <summary>Katalogdaki bir kitap. TotalCopies kütüphanenin sahip olduğu toplam kopya sayısıdır.</summary>
public sealed record Book(string Isbn, string Title, int TotalCopies);

/// <summary>Kütüphane üyesi: öğrenci (Standard) ya da öğretim üyesi (Premium).</summary>
public sealed record Member(string Id, string Name, MemberType Type);

/// <summary>Bir üyenin bir kitabı ödünç alması. İade edilene kadar aktiftir.</summary>
public sealed class Loan
{
    public Loan(Guid id, string memberId, string isbn, DateOnly borrowedOn, DateOnly dueDate)
    {
        Id = id;
        MemberId = memberId;
        Isbn = isbn;
        BorrowedOn = borrowedOn;
        DueDate = dueDate;
    }

    public Guid Id { get; }
    public string MemberId { get; }
    public string Isbn { get; }
    public DateOnly BorrowedOn { get; }
    public DateOnly DueDate { get; internal set; }
    public int RenewalCount { get; internal set; }
    public DateOnly? ReturnedOn { get; internal set; }
    public bool IsActive => ReturnedOn is null;
}

/// <summary>İade işleminin sonucu.</summary>
public sealed record ReturnReceipt(Guid LoanId, int LateDays, decimal LateFee);
