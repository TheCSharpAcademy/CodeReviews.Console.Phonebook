using Spectre.Console;
using Phonebook.Extensions;
using Phonebook.Services;

namespace Phonebook.UI;

internal static class UserInput
{
    internal static string GetSurname()
    {
        return AnsiConsole.Ask<string>("Enter a surname:").CleanCapitalization();
    }

    internal static string GetLastName()
    {
        return AnsiConsole.Ask<string>("Enter a last name:").CleanCapitalization();
    }

    internal static string GetCategoryName()
    {
        return AnsiConsole.Ask<string>("Enter the category's name:").CleanCapitalization();
    }

    internal static string GetEmail()
    {
        string email = AnsiConsole.Ask<string>("Enter an email [grey](example@domain.com)[/]:");
        while (!ContactValidator.Email(email))
        {
            AnsiConsole.MarkupLine("[red]Email is invalid. Email should have the following structure: 'example@domain.com'[/]");
            email = AnsiConsole.Ask<string>("Enter an email:");
        }
        return email.CleanUp();
    }

    internal static string GetPhoneNumber()
    {
        string phoneNumber = AnsiConsole.Ask<string>("Enter a phone number [grey](starting with '+')[/]:");

        Enums.PhoneValidation validation = ContactValidator.Phone(phoneNumber);

        while (validation != Enums.PhoneValidation.Valid)
        {
            var message = validation switch
            {
                Enums.PhoneValidation.MissingPrefix =>
                    "Phone number must start with '+'.",
                Enums.PhoneValidation.InvalidFormat =>
                    "Phone number contains invalid characters.",
                Enums.PhoneValidation.InvalidRegion =>
                    "Phone number is not valid for its country code.",
                // _ => throw new ArgumentOutOfRangeException()
            };

            AnsiConsole.MarkupLine($"[red]{message}[/]");
            phoneNumber = AnsiConsole.Ask<string>("Enter a phone number:");
            validation = ContactValidator.Phone(phoneNumber);
        }
        return ContactFormatter.Phone(phoneNumber);
    }
}