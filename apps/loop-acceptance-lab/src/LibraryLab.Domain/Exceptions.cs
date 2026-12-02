namespace LibraryLab.Domain;

/// <summary>Kütüphane kurallarının ihlal edildiği durumlar için temel istisna.</summary>
public abstract class LibraryException(string message) : Exception(message);

public sealed class BookNotFoundException(string isbn)
    : LibraryException($"Kitap bulunamadı: {isbn}");

public sealed class MemberNotFoundException(string memberId)
    : LibraryException($"Üye bulunamadı: {memberId}");

public sealed class LoanNotFoundException(Guid loanId)
    : LibraryException($"Aktif ödünç kaydı bulunamadı: {loanId}");

public sealed class BookUnavailableException(string isbn)
    : LibraryException($"Kitabın ödünç verilebilir kopyası yok: {isbn}");

public sealed class LoanLimitExceededException(string memberId, int limit)
    : LibraryException($"Üye {memberId} aktif ödünç limitine ({limit}) ulaştı.");

public sealed class DuplicateLoanException(string memberId, string isbn)
    : LibraryException($"Üye {memberId} bu kitabı zaten ödünç almış: {isbn}");

public sealed class RenewalNotAllowedException(Guid loanId, string reason)
    : LibraryException($"Ödünç {loanId} uzatılamaz: {reason}");

public sealed class ReservationNotAllowedException(string memberId, string isbn, string reason)
    : LibraryException($"Üye {memberId} için {isbn} rezerve edilemez: {reason}");
