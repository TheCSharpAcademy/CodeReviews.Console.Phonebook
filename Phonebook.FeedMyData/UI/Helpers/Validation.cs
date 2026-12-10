using System.ComponentModel.DataAnnotations;
using PhoneNumbers;
using Spectre.Console;

namespace Phonebook;

public static class Validate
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

    public static bool Phone(string input)
    {
        var phoneNumberUtil = PhoneNumberUtil.GetInstance();
        PhoneNumber phoneNumber;

        try
        {
            phoneNumber = phoneNumberUtil.Parse(input, null);
        }
        catch (NumberParseException)
        {
            AnsiConsole.MarkupLine($"[red]Phone number must start with '+'.\nThen, only numbers & blank space are allowed.[/]");
            return false;
        }

        var isValid = phoneNumberUtil.IsValidNumber(phoneNumber);

        if (isValid == false)
            AnsiConsole.MarkupLine($"[red]Mismatch between country code and phone number regional lenght.[/]");

        return isValid;
    }
}