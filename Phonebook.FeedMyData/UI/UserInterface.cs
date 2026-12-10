using Microsoft.EntityFrameworkCore;
using Phonebook.Data;
using Spectre.Console;

namespace Phonebook;

internal class UserInterface
{
    private readonly DbContextOptions<PhonebookContext> _contextOptions;

    public UserInterface(DbContextOptions<PhonebookContext> contextOptions)
    {
        _contextOptions = contextOptions;
    }

    public void CallMenu()
    {
        try
        {
            MainMenu();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            //DoSomething
        }
    }

    private void MainMenu()
    {
        while (true)
        {
            Displayer.CleanUI();

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.MenuChoice>()
                .Title("What do you want to do?")
                .UseConverter(choice => choice.GetDisplayName())
                .AddChoices(Enum.GetValues<Enums.MenuChoice>()));

            switch (selection)
            {
                case Enums.MenuChoice.viewItems:
                    ViewAll();
                    break;

                case Enums.MenuChoice.searchItems:
                    SearchContact();
                    break;

                case Enums.MenuChoice.addItem:
                    AddItem();
                    break;

                case Enums.MenuChoice.editItem:
                    EditItem();
                    break;

                case Enums.MenuChoice.deleteItem:
                    DeleteItem();
                    break;

                case Enums.MenuChoice.exit:
                    return;
            }
        }
    }

    private void ViewAll()
    {
        using var db = new PhonebookContext(_contextOptions);
        List<Contact> contacts = db.Contacts.OrderBy(c => c.Lastname).ToList();
        Displayer.PrintTable(contacts, "Contacts", Color.Yellow);

        Displayer.GoBackPressKey();
    }

    private void SearchContact()
    {
        Color color = Color.Yellow;
        AnsiConsole.MarkupLine($"[{color}]... Search ...[/]\n");
        using var db = new PhonebookContext(_contextOptions);
        List<Contact> searchResult = SearchIn(db.Contacts.ToList());

        if (searchResult.Count() == 0)
        {
            AnsiConsole.MarkupLine("No results found.");
            Displayer.GoBackPressKey();
            return;
        }

        Contact selection = ChoicesPrompt.SingleSelect(searchResult, "Result", color);
        if (selection.IdContact == -1)
            return;

        Displayer.PrintTable(selection, "Your selection", color);
        Displayer.GoBackPressKey();
    }

    private void AddItem()
    {
        Color color = Color.Green;

        while (true)
        {
            AnsiConsole.MarkupLine($"[{color}][bold]+ New Contact +[/][/]\n");

            string surname = GetSurname();
            string lastname = GetLastName();
            string email = GetEmail();
            string phoneNumber = GetPhoneNumber();
            Contact newContact = new(surname, lastname, phoneNumber, email);

            Displayer.PrintTable(newContact, "New Contact", color);

            if (AnsiConsole.Confirm("Add the contact to the Phonebook?"))
            {
                using var db = new PhonebookContext(_contextOptions);
                db.Add(newContact);
                db.SaveChanges();
                AnsiConsole.MarkupLine($"[{color}]The contact has been added.[/]");
            }
            AnsiConsole.WriteLine();
            if (!AnsiConsole.Confirm($"\n[{color}]Add[/] another contact?"))
                break;

            AnsiConsole.WriteLine("-------------------------------------");
            AnsiConsole.WriteLine();
        }
    }

    private void EditItem()
    {
        Color color = Color.Blue;

        while (true)
        {
            Displayer.CleanUI();
            AnsiConsole.MarkupLine($"[{color}][bold] * Edit Contact *[/][/]\n");

            List<Contact> contacts;
            Contact selection;
            using var db = new PhonebookContext(_contextOptions);

            Enums.SubMenuChoice menuSelection = ChoicesPrompt.SingleSelect("Choose an action", color);
            switch (menuSelection)
            {
                case Enums.SubMenuChoice.searchFilter:
                    var searchResult = SearchIn(db.Contacts.ToList());
                    if (searchResult.Count() == 0)
                    {
                        AnsiConsole.MarkupLine("No results found.");
                        Displayer.GoBackPressKey();
                        break;
                    }

                    selection = ChoicesPrompt.SingleSelect(searchResult, $"Results", color);
                    if (selection.IdContact == -1)
                        break;

                    List<Enums.EditContact> toEdit = ChoicesPrompt.MultiSelect("Choose what to edit", color);

                    if (toEdit.Contains(Enums.EditContact.surname))
                        selection.Surname = GetSurname();
                    else if (toEdit.Contains(Enums.EditContact.lastname))
                        selection.Lastname = GetLastName();
                    else if (toEdit.Contains(Enums.EditContact.email))
                        selection.Email = GetEmail();
                    else if (toEdit.Contains(Enums.EditContact.phoneNumber))
                        selection.PhoneNumber = GetPhoneNumber();

                    Displayer.PrintTable(selection, "Edited Contact", color);

                    // Continue Here

                    if (AnsiConsole.Confirm($"[{color}]Confirm the changes?[/]"))
                    {
                        db.SaveChanges();
                        AnsiConsole.MarkupLine($"The contact has been [green]sucessfully[/] [{color}]edited.[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"The changes are being discarded.");
                    }
                    break;

                case Enums.SubMenuChoice.viewAll:
                    contacts = db.Contacts.OrderBy(c => c.Lastname).ToList();

                    selection = ChoicesPrompt.SingleSelect(contacts, $"Select the contact to [{color}]edit[/]:", color);
                    if (selection.IdContact == -1)
                        break;

                    // EditConfirmationFlow(selection, color);
                    break;

                case Enums.SubMenuChoice.exit:
                    return;
            }
            if (db.Contacts.Count() == 0)
                break;
        }
    }

    private void DeleteItem()
    {
        Color color = Color.Red;

        while (true)
        {
            Displayer.CleanUI();
            AnsiConsole.MarkupLine($"[{color}][bold] x Delete Contact x[/][/]\n");

            List<Contact> contacts;
            List<Contact> selection;
            using var db = new PhonebookContext(_contextOptions);

            Enums.SubMenuChoice menuSelection = ChoicesPrompt.SingleSelect("Choose an action", color);
            switch (menuSelection)
            {
                case Enums.SubMenuChoice.searchFilter:
                    var searchResult = SearchIn(db.Contacts.ToList());
                    if (searchResult.Count() == 0)
                    {
                        AnsiConsole.MarkupLine("No results found.");
                        Displayer.GoBackPressKey();
                        break;
                    }

                    selection = ChoicesPrompt.MultiSelect(searchResult, $"Results", color);
                    if (selection.Any(c => c.IdContact == -1))
                        break;

                    DeletionConfirmationFlow(selection, color);
                    break;

                case Enums.SubMenuChoice.viewAll:
                    contacts = db.Contacts.OrderBy(c => c.Lastname).ToList();

                    selection = ChoicesPrompt.MultiSelect(contacts, $"Select the contacts to [{color}]delete[/]:", color);
                    if (selection.Any(c => c.IdContact == -1))
                        break;

                    DeletionConfirmationFlow(selection, color);
                    break;

                case Enums.SubMenuChoice.deleteAll:
                    AnsiConsole.MarkupLine($"[{color}]! Danger Zone ![/]\n");
                    AnsiConsole.MarkupLine("You are about to delete all data in your Phonebook.");
                    if (AnsiConsole.Confirm($"Do you want to [{color}]delete all[/] you contacts?"))
                        if (AnsiConsole.Confirm($"This action [{color}]cannot be cancelled[/]. Confirm?"))
                        {
                            contacts = db.Contacts.OrderByDescending(c => c.IdContact).ToList();
                            foreach (Contact c in contacts)
                                db.Remove(c);
                            db.SaveChanges();
                            AnsiConsole.MarkupLine($"[green]The contacts have been deleted.[/]");

                            Displayer.GoBackPressKey();
                            return;
                        }
                    break;

                case Enums.SubMenuChoice.exit:
                    return;
            }
            if (db.Contacts.Count() == 0)
                break;
        }
    }

    private void DeletionConfirmationFlow(List<Contact> selection, Color color)
    {
        using var db = new PhonebookContext(_contextOptions);

        Displayer.PrintTable(selection, "Contacts to Delete", color);

        if (AnsiConsole.Confirm($"Are you sure you want to [{color}]delete[/] the selection?"))
        {
            foreach (Contact c in selection)
                db.Remove(c);
            db.SaveChanges();
            AnsiConsole.MarkupLine($"The contacts have been [green]sucessfully[/] [{color}]deleted.[/]");
        }
    }

    private List<Contact> SearchIn(List<Contact> contacts)
    {
        string keyword = AnsiConsole.Ask<string>("Enter a search term:");
        return Search.Keyword(contacts, keyword);
    }

    private string GetSurname()
    {
        return AnsiConsole.Ask<string>("Enter a surname:").CleanCapitalization();
    }

    private string GetLastName()
    {
        return AnsiConsole.Ask<string>("Enter a last name:").CleanCapitalization();
    }
    private string GetEmail()
    {
        string email = AnsiConsole.Ask<string>("Enter an email:");
        while (!Validate.Email(email))
        {
            AnsiConsole.MarkupLine("[red]Email is invalid. Email should have the following structure: 'example@domain.com'[/]");
            email = AnsiConsole.Ask<string>("Enter an email:");
        }
        return email.CleanUp();
    }

    private string GetPhoneNumber()
    {
        string phoneNumber = AnsiConsole.Ask<string>("Enter a phone number :");
        while (!Validate.Phone(phoneNumber))
        {
            phoneNumber = AnsiConsole.Ask<string>("Enter a phone number:");
        }
        return Format.Phone(phoneNumber);
    }
}