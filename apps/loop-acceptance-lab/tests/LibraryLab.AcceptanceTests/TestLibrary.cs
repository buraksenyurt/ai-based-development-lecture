using LibraryLab.Domain;

namespace LibraryLab.AcceptanceTests;

/// <summary>Kabul testlerinin ortak başlangıç verisi.</summary>
internal static class TestLibrary
{
    public const string Clean = "978-0132350884";      // Clean Code, 2 kopya
    public const string Ddd = "978-0321125217";        // Domain-Driven Design, 1 kopya
    public const string Refactoring = "978-0134757599"; // Refactoring, 1 kopya
    public const string Pragmatic = "978-0135957059";   // The Pragmatic Programmer, 1 kopya
    public const string Sicp = "978-0262510875";        // SICP, 1 kopya
    public const string Gof = "978-0201633610";         // Design Patterns, 1 kopya
    public const string Missing = "978-0000000000";

    public const string Ayse = "M-001"; // Standard
    public const string Burak = "M-002"; // Standard
    public const string Cem = "M-003";  // Premium

    public static readonly DateOnly Day0 = new(2026, 3, 2);

    public static LibraryService Create()
    {
        var library = new LibraryService();
        library.AddBook(Clean, "Clean Code", 2);
        library.AddBook(Ddd, "Domain-Driven Design", 1);
        library.AddBook(Refactoring, "Refactoring", 1);
        library.AddBook(Pragmatic, "The Pragmatic Programmer", 1);
        library.AddBook(Sicp, "Structure and Interpretation of Computer Programs", 1);
        library.AddBook(Gof, "Design Patterns", 1);

        library.RegisterMember(Ayse, "Ayşe", MemberType.Standard);
        library.RegisterMember(Burak, "Burak", MemberType.Standard);
        library.RegisterMember(Cem, "Cem", MemberType.Premium);
        return library;
    }
}
