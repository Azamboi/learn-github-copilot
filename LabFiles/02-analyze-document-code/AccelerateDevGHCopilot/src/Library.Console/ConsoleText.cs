using Library.ApplicationCore.Enums;

namespace Library.Console;

public enum ConsoleLanguage
{
    English,
    Uzbek
}

public class ConsoleText
{
    public ConsoleLanguage Language { get; }

    public string TooManyPatrons { get; init; } = "";
    public string NoPatronsFound { get; init; } = "";
    public string MatchingPatrons { get; init; } = "";
    public string SearchPrompt { get; init; } = "";
    public string InvalidPatronNumber { get; init; } = "";
    public string InputOptions { get; init; } = "";
    public string ReturnLoanOption { get; init; } = "";
    public string ExtendLoanOption { get; init; } = "";
    public string RenewMembershipOption { get; init; } = "";
    public string NewSearchOption { get; init; } = "";
    public string QuitOption { get; init; } = "";
    public string SelectItemHint { get; init; } = "";
    public string InvalidInput { get; init; } = "";
    public string PatronName { get; init; } = "";
    public string MembershipExpiration { get; init; } = "";
    public string PatronLoans { get; init; } = "";
    public string InvalidLoanNumber { get; init; } = "";
    public string BookTitle { get; init; } = "";
    public string BookAuthor { get; init; } = "";
    public string DueDate { get; init; } = "";
    public string Returned { get; init; } = "";
    public string ReturnedTrue { get; init; } = "";
    public string ReturnedFalse { get; init; } = "";

    private ConsoleText(ConsoleLanguage language)
    {
        Language = language;
    }

    public static ConsoleText ChooseLanguage()
    {
        while (true)
        {
            System.Console.WriteLine("Select language / Tilni tanlang:");
            System.Console.WriteLine("1) English");
            System.Console.WriteLine("2) O'zbekcha");
            System.Console.Write("> ");

            switch (System.Console.ReadLine()?.Trim())
            {
                case "1":
                    return English;
                case "2":
                    return Uzbek;
                default:
                    System.Console.WriteLine("Invalid choice. Enter 1 or 2. / Noto'g'ri tanlov. 1 yoki 2 ni kiriting.");
                    break;
            }
        }
    }

    public string FormatReturned(DateTime? returnDate) =>
        returnDate != null ? ReturnedTrue : ReturnedFalse;

    public string GetStatus(LoanReturnStatus status)
    {
        if (Language == ConsoleLanguage.English)
            return EnumHelper.GetDescription(status);

        return status switch
        {
            LoanReturnStatus.Success => "Kitob muvaffaqiyatli qaytarildi.",
            LoanReturnStatus.LoanNotFound => "Ijara topilmadi.",
            LoanReturnStatus.AlreadyReturned => "Bu kitob allaqachon qaytarilgan.",
            LoanReturnStatus.Error => "Kitobni qaytarishda xatolik yuz berdi.",
            _ => EnumHelper.GetDescription(status)
        };
    }

    public string GetStatus(LoanExtensionStatus status)
    {
        if (Language == ConsoleLanguage.English)
            return EnumHelper.GetDescription(status);

        return status switch
        {
            LoanExtensionStatus.Success => "Kitob muddati 14 kunga uzaytirildi.",
            LoanExtensionStatus.LoanNotFound => "Ijara topilmadi.",
            LoanExtensionStatus.LoanExpired => "Muddati o'tgan kitobni uzaytirib bo'lmaydi. Avval qaytaring.",
            LoanExtensionStatus.MembershipExpired => "A'zolik muddati tugagan. Kitob muddatini uzaytirib bo'lmaydi.",
            LoanExtensionStatus.LoanReturned => "Kitob allaqachon qaytarilgan.",
            LoanExtensionStatus.Error => "Kitob muddatini uzaytirishda xatolik yuz berdi.",
            _ => EnumHelper.GetDescription(status)
        };
    }

    public string GetStatus(MembershipRenewalStatus status)
    {
        if (Language == ConsoleLanguage.English)
            return EnumHelper.GetDescription(status);

        return status switch
        {
            MembershipRenewalStatus.Success => "A'zolik muddati muvaffaqiyatli uzaytirildi.",
            MembershipRenewalStatus.PatronNotFound => "Kitobxon topilmadi.",
            MembershipRenewalStatus.TooEarlyToRenew => "A'zolikni yangilashga hali erta.",
            MembershipRenewalStatus.LoanNotReturned => "Muddati o'tgan qaytarilmagan kitob bor. Avval kitobni qaytaring.",
            MembershipRenewalStatus.Error => "A'zolikni yangilashda xatolik yuz berdi.",
            _ => EnumHelper.GetDescription(status)
        };
    }

    public static ConsoleText English { get; } = new(ConsoleLanguage.English)
    {
        TooManyPatrons = "More than 20 patrons satisfy the search, please provide more specific input...",
        NoPatronsFound = "No matching patrons found.",
        MatchingPatrons = "Matching Patrons:",
        SearchPrompt = "Enter a string to search for patrons by name: ",
        InvalidPatronNumber = "Invalid patron number. Please try again.",
        InputOptions = "Input Options:",
        ReturnLoanOption = " - \"r\" to mark as returned",
        ExtendLoanOption = " - \"e\" to extend the book loan",
        RenewMembershipOption = " - \"m\" to extend patron's membership",
        NewSearchOption = " - \"s\" for new search",
        QuitOption = " - \"q\" to quit",
        SelectItemHint = "Or type a number to select a list item.",
        InvalidInput = "Invalid input. Please try again.",
        PatronName = "Name:",
        MembershipExpiration = "Membership Expiration:",
        PatronLoans = "Book Loans:",
        InvalidLoanNumber = "Invalid book loan number. Please try again.",
        BookTitle = "Book title:",
        BookAuthor = "Book Author:",
        DueDate = "Due date:",
        Returned = "Returned:",
        ReturnedTrue = "True",
        ReturnedFalse = "False"
    };

    public static ConsoleText Uzbek { get; } = new(ConsoleLanguage.Uzbek)
    {
        TooManyPatrons = "20 tadan ko'p kitobxon topildi, aniqroq ism kiriting...",
        NoPatronsFound = "Mos kitobxon topilmadi.",
        MatchingPatrons = "Topilgan kitobxonlar:",
        SearchPrompt = "Kitobxon ismini kiriting: ",
        InvalidPatronNumber = "Noto'g'ri kitobxon raqami. Qaytadan urinib ko'ring.",
        InputOptions = "Tanlovlar:",
        ReturnLoanOption = " - \"r\" - kitobni qaytarilgan deb belgilash",
        ExtendLoanOption = " - \"e\" - muddatni uzaytirish",
        RenewMembershipOption = " - \"m\" - a'zolikni uzaytirish",
        NewSearchOption = " - \"s\" - yangi qidiruv",
        QuitOption = " - \"q\" - chiqish",
        SelectItemHint = "Yoki ro'yxatdagi raqamni kiriting.",
        InvalidInput = "Noto'g'ri buyruq. Qaytadan urinib ko'ring.",
        PatronName = "Ism:",
        MembershipExpiration = "A'zolik muddati:",
        PatronLoans = "Olingan kitoblar:",
        InvalidLoanNumber = "Noto'g'ri kitob raqami. Qaytadan urinib ko'ring.",
        BookTitle = "Kitob nomi:",
        BookAuthor = "Muallif:",
        DueDate = "Qaytarish muddati:",
        Returned = "Qaytarilgan:",
        ReturnedTrue = "Ha",
        ReturnedFalse = "Yo'q"
    };
}
