using System.ComponentModel.DataAnnotations;
using PhoneNumbers;
using Spectre.Console;

namespace Phonebook.Services;

internal static class ContactValidator
{
    public static bool Email(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var attribute = new EmailAddressAttribute();
        if (!attribute.IsValid(email))
            return false;

        string domain = email.Substring(email.LastIndexOf('@') + 1);
        string[] domainLabels = domain.Split('.');

        return domainLabels.Length > 1;
    }

    public static Enums.PhoneValidation Phone(string input)
    {
        if (!input.StartsWith("+"))
            return Enums.PhoneValidation.MissingPrefix;

        try
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            var phoneNumber = phoneNumberUtil.Parse(input, null);

            return phoneNumberUtil.IsValidNumber(phoneNumber)
                ? Enums.PhoneValidation.Valid
                : Enums.PhoneValidation.InvalidRegion;
        }
        catch (NumberParseException)
        {
            return Enums.PhoneValidation.InvalidFormat;
        }
    }
}