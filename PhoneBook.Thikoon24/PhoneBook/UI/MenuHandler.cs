using PhoneBook.Helpers;
using PhoneBook.Models;
using PhoneBook.Services;
using Spectre.Console;

namespace PhoneBook.UI;

internal class MenuHandler(PhoneBookService phoneBookService, EmailSender emailSender)
{
    private readonly PhoneBookService _phoneBookService = phoneBookService;
    private readonly EmailSender _emailSender = emailSender;

    public async Task RunAsync()
    {
        while (true)
        {
            var input = UserInput.GetMainMenuInput("Select an option:");

            switch (input)
            {
                case Enums.MainMenuOptions.CreateContact:
                    await HandleCreateContactMenu();
                    break;
                case Enums.MainMenuOptions.ManageContacts:
                    await HandleManageContactsMenu();
                    break;
                case Enums.MainMenuOptions.SendEmail:
                    await SendEmailAsync();
                    break;
                case Enums.MainMenuOptions.Exit:
                    AnsiConsole.WriteLine("Exiting application.");
                    return;
            }
        }
    }

    private async Task SendEmailAsync()
    {
        var to = UserInput.GetValidEmailInput("Recipient email:");
        if (to is null)
            return;

        var subject = AnsiConsole.Ask<string>("Subject:");
        var body = AnsiConsole.Ask<string>("Message:");

        await _emailSender.SendAsync(to, subject, body);
        AnsiConsole.MarkupLine("[green]Email sent.[/]");
        UserInput.PressAnyKeyToContinue();
    }

    private async Task HandleCreateContactMenu()
    {
        string? name = UserInput.GetValidNameInput("Enter the name of the contact:");
        if (name is null)
        {
            AnsiConsole.Clear();
            return;
        }

        string? email = string.Empty;
        bool validEmail = false;

        while (!validEmail)
        {
            email = UserInput.GetValidEmailInput("Enter the email of the contact:");

            if (email is null)
            {
                AnsiConsole.Clear();
                return;
            }

            if (!await _phoneBookService.IsEmailAvailableAsync(email))
            {
                UserInput.ShowError("That email is already registered");
            }
            else
            {
                validEmail = true;
            }
        }

        string? phoneNumber = UserInput.GetValidPhoneNumberInput("Enter the phone number of the contact:", "ES");

        if (phoneNumber is null)
        {
            AnsiConsole.Clear();
            return;
        }

        var categories = (await _phoneBookService.GetAllCategoriesAsync()).Where(category => category.CategoryId != 1).ToList();

        int? categoryId = null;

        if (categories.Count > 0)
        {
            var selectedCategory = AnsiConsole.Prompt(
                new SelectionPrompt<Category>()
                    .Title("Select a category for this contact:")
                    .AddChoices(categories)
                    .UseConverter(category => category.Name));

            categoryId = selectedCategory.CategoryId;
        }

        var addResult = await _phoneBookService.CreateContactAsync(name, email, phoneNumber, categoryId);

        AnsiConsole.Clear();

        if (addResult.success)
        {
            AnsiConsole.MarkupLine("[green]Contact created succesfully.[/]");
        }
        else
        {
            UserInput.ShowError(addResult.errorMessage);
        }
    }

    private async Task HandleManageContactsMenu()
    {
        while (true)
        {
            var input = UserInput.GetContactMenuInput("Select an option:");

            switch (input)
            {
                case Enums.ContactMenuOptions.ManageCategories:
                    AnsiConsole.Clear();
                    await ManageCategoriesMenuAsync();
                    break;
                case Enums.ContactMenuOptions.ViewAllContacts:
                    AnsiConsole.Clear();
                    await ViewAllContactsMenu();
                    break;
                case Enums.ContactMenuOptions.UpdateContact:
                    AnsiConsole.Clear();
                    await UpdateContactMenu();
                    break;
                case Enums.ContactMenuOptions.DeleteContact:
                    AnsiConsole.Clear();
                    await DeleteContactMenu();
                    break;
                case Enums.ContactMenuOptions.Exit:
                    AnsiConsole.Clear();
                    return;
            }
        }
    }

    private async Task ManageCategoriesMenuAsync()
    {
        while (true)
        {
            switch (UserInput.GetCategoryMenuInput("Manage categories:"))
            {
                case Enums.CategoryMenuOptions.View:
                    AnsiConsole.Clear();
                    await ViewCategoriesAsync();
                    break;
                case Enums.CategoryMenuOptions.Create:
                    AnsiConsole.Clear();
                    await CreateCategoryMenuAsync();
                    break;
                case Enums.CategoryMenuOptions.Rename:
                    AnsiConsole.Clear();
                    await RenameCategoryMenuAsync();
                    break;
                case Enums.CategoryMenuOptions.Delete:
                    AnsiConsole.Clear();
                    await DeleteCategoryMenuAsync();
                    break;
                case Enums.CategoryMenuOptions.Back:
                    AnsiConsole.Clear();
                    return;
            }
        }
    }

    private async Task ViewCategoriesAsync()
    {
        var categories = await _phoneBookService.GetAllCategoriesAsync();

        if (categories.Count == 0)
        {
            UserInput.ShowWarning("No categories found.");
            UserInput.PressAnyKeyToContinue();
            return;
        }

        var table = new Table().AddColumn("Category");

        foreach (var category in categories)
        {
            table.AddRow(Markup.Escape(category.Name));
        }

        AnsiConsole.Write(table);
        UserInput.PressAnyKeyToContinue();
    }

    private async Task<Category?> SelectCategoryAsync(string prompt)
    {
        var categories = (await _phoneBookService.GetAllCategoriesAsync()).Where(category => category.CategoryId != 1).ToList();

        if (categories.Count == 0)
        {
            UserInput.ShowWarning("No categories available to rename.");
            return null;
        }

        return UserInput.GetCategorySelectionInput(prompt, categories);
    }

    private static void ShowCategoryResult((bool success, string errorMessage) result, string successMessage)
    {
        if (result.success)
        {
            AnsiConsole.MarkupLine($"[green]{successMessage}[/]");
        }
        else
        {
            UserInput.ShowError(result.errorMessage);
        }
    }

    private async Task CreateCategoryMenuAsync()
    {
        var name = UserInput.GetValidNameInput("Category name:");
        if (name is null)
            return;

        var result = await _phoneBookService.CreateCategoryAsync(name);

        AnsiConsole.Clear();

        ShowCategoryResult(result, "Category created.");
    }

    private async Task RenameCategoryMenuAsync()
    {
        var category = await SelectCategoryAsync("Select a category to rename:");
        if (category is null)
            return;

        var newName = UserInput.GetValidNameInput("New category name:");
        if (newName is null)
            return;

        var result = await _phoneBookService.RenameCategoryAsync(category.CategoryId, newName);

        AnsiConsole.Clear();

        ShowCategoryResult(result, "Category renamed.");
    }

    private async Task DeleteCategoryMenuAsync()
    {
        var categories = (await _phoneBookService.GetAllCategoriesAsync()).Where(category => category.CategoryId != 1).ToList();

        if (categories.Count == 0)
        {
            UserInput.ShowWarning("No categories available to delete.");
            return;
        }

        var category = UserInput.GetCategorySelectionInput(
            "Select a category to delete:",
            categories);

        if (!UserInput.ConfirmCategoryDeletion(category))
            return;

        var result = await _phoneBookService.DeleteCategoryByIdAsync(category.CategoryId);

        AnsiConsole.Clear();

        ShowCategoryResult(result, "Category deleted; its contacts are now Uncategorized.");
    }

    private async Task ViewAllContactsMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            UserInput.ShowWarning("No contacts found. Please create a contact first");
            return;
        }

        var table = new Table()
            .AddColumn("Name")
            .AddColumn("Email")
            .AddColumn("Phone Number")
            .AddColumn("Category");

        foreach (var contact in contacts)
        {
            table.AddRow(
                Markup.Escape(contact.Name),
                Markup.Escape(contact.Email),
                Markup.Escape(contact.PhoneNumber),
                Markup.Escape(contact.Category.Name));
        }

        AnsiConsole.Write(table);
        UserInput.PressAnyKeyToContinue();
    }

    private async Task UpdateContactMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            UserInput.ShowWarning("No contacts found. Please create a contact first");
            return;
        }

        var selectedContact = UserInput.GetContactSelectionInput("Select the contact you wish to modify:", contacts);

        string? name = selectedContact.Name;
        string? email = selectedContact.Email;
        string? phoneNumber = selectedContact.PhoneNumber;
        int categoryId = selectedContact.CategoryId;
        string categoryName = selectedContact.Category.Name;

        while (true)
        {
            AnsiConsole.MarkupLine($"[cyan]Selected Contact: \nName: {selectedContact.Name}, Email: {selectedContact.Email}, Phone Number: {selectedContact.PhoneNumber}, Category: {selectedContact.Category.Name}\n[/]");
            AnsiConsole.MarkupLine($"[cyan]Modified Contact: \nName: {name}, Email: {email}, Phone Number: {phoneNumber}, Category: {categoryName}\n[/]");

            var input = UserInput.GetUpdateContactOptionInput("Select the field you wish to modify:");

            switch (input)
            {
                case Enums.UpdateContactOptions.UpdateName:
                    name = UserInput.GetValidNameInput("Enter a new name for your contact.");

                    if (name is null)
                    {
                        name = selectedContact.Email;
                        break;
                    }
                    break;
                case Enums.UpdateContactOptions.UpdateEmail:
                    email = UserInput.GetValidEmailInput("Enter a new email for your contact.");

                    if (email is null)
                    {
                        email = selectedContact.Email;
                        break;
                    }

                    if (!await _phoneBookService.IsEmailAvailableAsync(email))
                        UserInput.ShowError("That email is already registered");
                    break;
                case Enums.UpdateContactOptions.UpdatePhoneNumber:
                    phoneNumber = UserInput.GetValidPhoneNumberInput("Enter a new phone number for your contact.", "ES");

                    if (phoneNumber is null)
                    {
                        phoneNumber = selectedContact.PhoneNumber;
                        break;
                    }
                    break;
                case Enums.UpdateContactOptions.UpdateCategory:
                        var categories = (await _phoneBookService.GetAllCategoriesAsync())
                            .Where(category => category.CategoryId != 1)
                            .ToList();

                        if (categories.Count == 0)
                        {
                            categoryId = 1;
                            categoryName = "Uncategorized";
                            UserInput.ShowWarning(
                                "No other categories are available. The contact will use Uncategorized.");
                            break;
                        }

                        var category = UserInput.GetCategorySelectionInput(
                            "Select a category for this contact:",
                            categories);

                        categoryId = category.CategoryId;
                        categoryName = category.Name;
                        break;
                case Enums.UpdateContactOptions.Confirm:
                    selectedContact.Name = name;
                    selectedContact.Email = email;
                    selectedContact.PhoneNumber = phoneNumber;
                    selectedContact.CategoryId = categoryId;

                    var updateResult = await _phoneBookService.UpdateContactAsync(selectedContact);

                    AnsiConsole.Clear();

                    if (updateResult.success)
                    {
                        AnsiConsole.MarkupLine("[green]Contact succesfully updated[/]");
                    }
                    else
                    {
                        UserInput.ShowError(updateResult.errorMessage);
                    }
                    return;
                case Enums.UpdateContactOptions.Cancel:
                    AnsiConsole.Clear();
                    return;
            }

            AnsiConsole.Clear();
        }
    }

    private async Task DeleteContactMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            UserInput.ShowWarning("No contacts found. Please create a contact first");
            return;
        }

        var selectedContact = UserInput.GetContactSelectionInput("Select the contact you to delete:", contacts);

        var deleteResult = await _phoneBookService.DeleteContactByIdAsync(selectedContact.ContactId);

        AnsiConsole.Clear();

        if (deleteResult.success)
        {
            AnsiConsole.MarkupLine("[green]Contact successfully deleted.[/]");
        }
        else
        {
            UserInput.ShowError(deleteResult.errorMessage);
        }
    }
}