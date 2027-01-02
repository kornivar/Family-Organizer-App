using System.Net.Mail;
using System.Text.RegularExpressions;

namespace MauiApp1.Services;

public static class AuthValidationService
{


    private static readonly Regex LetterRegex = new(@"\p{L}", RegexOptions.Compiled);
    private static readonly Regex SpecialCharRegex = new(@"[^a-zA-Zа-яА-ЯёЁіІїЇєЄґҐ0-9\s]", RegexOptions.Compiled);
    private static readonly Regex InviteCodeRegex = new(@"^FAM-[A-Z0-9]{6}$", RegexOptions.Compiled);


    public static (bool IsValid, string? ErrorMessage) ValidatePin(string? pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
            return (false, "Введіть PIN-код.");

        var trimmed = pin.Trim();
        if (trimmed.Length < 4)
            return (false, "PIN-код має містити щонайменше 4 символи.");

        if (!trimmed.All(char.IsDigit))
            return (false, "PIN-код має містити лише цифри.");

        return (true, null);
    }


    public static (bool IsValid, string? ErrorMessage) ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, "Введіть електронну пошту.");

        var trimmed = email.Trim();
        try
        {
            var address = new MailAddress(trimmed);
            if (!string.Equals(address.Address, trimmed, StringComparison.OrdinalIgnoreCase))
                return (false, "Некоректний формат пошти.");

            var host = address.Host;
            var dotIndex = host.LastIndexOf('.');
            if (dotIndex <= 0 || dotIndex >= host.Length - 1)
                return (false, "Вкажіть коректний домен пошти.");
        }
        catch
        {
            return (false, "Введіть коректну електронну пошту.");
        }

        return (true, null);
    }


    public static (bool IsValid, string? ErrorMessage) ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return (false, "Введіть пароль.");

        if (password.Length < 8)
            return (false, "Пароль має містити щонайменше 8 символів.");

        if (!LetterRegex.IsMatch(password))
            return (false, "Пароль має містити хоча б одну літеру.");

        if (!SpecialCharRegex.IsMatch(password))
            return (false, "Пароль має містити хоча б один спеціальний знак.");

        return (true, null);
    }


    public static (bool IsValid, string? ErrorMessage) ValidateInviteCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (false, "Введіть код запрошення.");

        var normalized = code.Trim().ToUpperInvariant();
        if (!InviteCodeRegex.IsMatch(normalized))
            return (false, "Формат коду: FAM-XXXXXX (6 літер або цифр).");

        return (true, null);
    }
}