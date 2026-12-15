using PhoneNumbers;
using System.Net.Mail;

namespace PhoneBook.Helpers;

internal static class Validation
{
    public static bool IsNameValid(string input)
    {
        return !string.IsNullOrWhiteSpace(input) && input.Trim().All(c => char.IsLetter(c) || c == ' ');
    }

    public static bool IsEmailValid(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var email = input.Trim();

        return MailAddress.TryCreate(email, out var address) && string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsPhoneNumberValid(string input, string region)
    {
        PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();
        if (string.IsNullOrWhiteSpace(input))
            return false;

        try
        {
            var number = phoneUtil.Parse(input, region);
            return phoneUtil.IsValidNumber(number);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}
