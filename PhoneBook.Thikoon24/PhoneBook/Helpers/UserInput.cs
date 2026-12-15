using PhoneBook.Models;
using PhoneBook.UI.Enums;
using Spectre.Console;

namespace PhoneBook.Helpers;

internal static class UserInput
{
    public static MainMenuOptions GetMainMenuInput(string prompt) => 
        AnsiConsole.Prompt(new SelectionPrompt<MainMenuOptions>().
        Title(prompt).
        AddChoices(Enum.GetValues<MainMenuOptions>())
        .UseConverter(choice => choice switch
        {
            MainMenuOptions.CreateContact => "Create a new contact",
            MainMenuOptions.ManageContacts => "Manage Contacts",
            MainMenuOptions.SendEmail => "Send an email",
            MainMenuOptions.Exit => "Exit",
            _ => choice.ToString()
        }));

    public static ContactMenuOptions GetContactMenuInput(string prompt) => 
        AnsiConsole.Prompt(new SelectionPrompt<ContactMenuOptions>().
        Title(prompt).
        AddChoices(Enum.GetValues<ContactMenuOptions>())
        .UseConverter(choice => choice switch
        {
            ContactMenuOptions.ManageCategories => "Manage categories",
            ContactMenuOptions.ViewAllContacts => "View all contacts",
            ContactMenuOptions.UpdateContact => "Update an existing contact",
            ContactMenuOptions.DeleteContact => "Delete a contact",
            ContactMenuOptions.Exit => "Back to menu",
            _ => choice.ToString()
        }));

    public static UpdateContactOptions GetUpdateContactOptionInput(string prompt) => 
        AnsiConsole.Prompt(new SelectionPrompt<UpdateContactOptions>().
        Title(prompt).
        AddChoices(Enum.GetValues<UpdateContactOptions>())
        .UseConverter(choice => choice switch
        {
            UpdateContactOptions.UpdateName => "Change Name",
            UpdateContactOptions.UpdateEmail => "Change Email",
            UpdateContactOptions.UpdatePhoneNumber => "Change Phone Number",
            UpdateContactOptions.UpdateCategory => "Change Category",
            UpdateContactOptions.Confirm => "Confirm changes",
            UpdateContactOptions.Cancel => "Cancel operation",
            _ => choice.ToString()
        }));

    public static CategoryMenuOptions GetCategoryMenuInput(string prompt) =>
    AnsiConsole.Prompt(new SelectionPrompt<CategoryMenuOptions>()
        .Title(prompt)
        .AddChoices(Enum.GetValues<CategoryMenuOptions>())
        .UseConverter(choice => choice switch
        {
            CategoryMenuOptions.View => "View categories",
            CategoryMenuOptions.Create => "Create a category",
            CategoryMenuOptions.Rename => "Rename a category",
            CategoryMenuOptions.Delete => "Delete a category",
            CategoryMenuOptions.Back => "Back",
            _ => choice.ToString()
        }));

    public static string? GetValidNameInput(string prompt) => GetValidInput(prompt, Validation.IsNameValid, "[red]Name must contain letters only.[/]");

    public static string? GetValidEmailInput(string prompt) => GetValidInput(prompt, Validation.IsEmailValid, "[red]Invalid email format. Example: someone@example.com[/]");

    public static string? GetValidPhoneNumberInput(string prompt, string region) => GetValidInput(prompt, input => Validation.IsPhoneNumberValid(input, region), "[red]Invalid phone number.[/]");

    private static string? GetValidInput(string prompt, Func<string, bool> isValid, string errorMessage)
    {
        while (true)
        {
            var input = AnsiConsole.Ask<string>($"{prompt} (type 'back' to cancel)");

            if (string.Equals(input.Trim(), "back", StringComparison.OrdinalIgnoreCase))
                return null;

            if (isValid(input))
                return input.Trim();

            ShowError(errorMessage);
        }
    }

    public static Category GetCategorySelectionInput(string prompt, List<Category> categories)
    {
        return AnsiConsole.Prompt(new SelectionPrompt<Category>()
            .Title(prompt)
            .AddChoices(categories)
            .UseConverter(category => category.Name));
    }

    public static bool ConfirmCategoryDeletion(Category category)
    {
        return AnsiConsole.Confirm($"Delete '{Markup.Escape(category.Name)}'? Its contacts will become Uncategorized.");
    }

    public static Contact GetContactSelectionInput(string prompt, List<Contact> contacts)
    {
        return AnsiConsole.Prompt(new SelectionPrompt<Contact>()
            .Title(prompt)
            .AddChoices(contacts)
            .UseConverter(contact => $"Name: {contact.Name}, Email: {contact.Email}, Phone Number: {contact.PhoneNumber}"));
    }

    public static void PressAnyKeyToContinue()
    {
        AnsiConsole.WriteLine("Press any key to continue");
        AnsiConsole.Console.Input.ReadKey(false);
        AnsiConsole.Clear();
    }

    public static void ShowError(string message)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }

    public static void ShowWarning(string message)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[yellow]{Markup.Escape(message)}[/]");
    }
}
