using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using Phonebook.Data;
using Phonebook.UI;
using Phonebook.Services;
using Phonebook.Extensions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Phonebook;

internal partial class UserInterface
{
    private readonly DbContextOptions<PhonebookContext> _contextOptions;

    public UserInterface(DbContextOptions<PhonebookContext> contextOptions)
    {
        _contextOptions = contextOptions;
    }

    public void MainMenuSelector()
    {
        {

        }
    }

    public void MainMenu()
    {
        while (true)
        {
            Displayer.CleanUI();

            using var db = new PhonebookContext(_contextOptions);
            Enums.MenuChoice[] choices;
            choices = QueryContacts(db).Count == 0
                ? choices = [Enums.MenuChoice.addItem, Enums.MenuChoice.exit]
                : choices = Enum.GetValues<Enums.MenuChoice>();

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.MenuChoice>()
                .Title("What do you want to do?")
                .UseConverter(choice => choice.GetDisplayName())
                .AddChoices(choices));

            switch (selection)
            {
                case Enums.MenuChoice.viewItems:
                    ViewAll();
                    break;

                case Enums.MenuChoice.searchItems:
                    MenuSearch();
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
        List<Contact> contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();
        Displayer.PrintTable(contacts, "Contacts", Color.Yellow);

        Displayer.GoBackPressKey();
    }

    private void MenuSearch()
    {
        Color color = Color.Yellow;
        AnsiConsole.MarkupLine($"[{color}]... Search ...[/]\n");

        using var db = new PhonebookContext(_contextOptions);
        List<Contact> searchResult = QueryContacts(db);
        if (searchResult.Count() == 0)
            return;

        Displayer.PrintTable(searchResult, "Result", color);
        Displayer.GoBackPressKey();
    }

    private void AddItem()
    {
        Color color = Color.Green;

        while (true)
        {
            AnsiConsole.MarkupLine($"[{color}][bold]+ New Contact +[/][/]\n");

            string surname = UserInput.GetSurname();
            string lastname = UserInput.GetLastName();
            string email = UserInput.GetEmail();
            string phoneNumber = UserInput.GetPhoneNumber();
            Contact newContact = new(surname, lastname, phoneNumber, email);

            Displayer.PrintTable(newContact, "New Contact", color);

            if (AnsiConsole.Confirm("Add the contact to the Phonebook?"))
            {
                using var db = new PhonebookContext(_contextOptions);
                db.Add(newContact);
                SaveChanges(db);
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
                    List<Contact> searchResult = SearchContacts(db);
                    if (searchResult.Count() == 0)
                        break;

                    selection = ChoicesPrompt.SingleSelect(searchResult, $"Results", color);
                    if (selection.IdContact == -1)
                        break;

                    EditContactFlow(selection, color, db);
                    break;

                case Enums.SubMenuChoice.viewAll:

                    contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();

                    selection = ChoicesPrompt.SingleSelect(contacts, $"Select the contact to [{color}]edit[/]:", color);
                    if (selection.IdContact == -1)
                        break;

                    EditContactFlow(selection, color, db);
                    break;

                case Enums.SubMenuChoice.exit:
                    return;
            }
        }
    }

    private void EditContactFlow(Contact selection, Color color, PhonebookContext db)
    {
        Displayer.PrintTable(selection, "Selected Contact", Color.White);

        Contact edited = new Contact
        {
            Surname = selection.Surname,
            Lastname = selection.Lastname,
            Email = selection.Email,
            PhoneNumber = selection.PhoneNumber
        };
        List<Enums.EditContact> toEdit = ChoicesPrompt.MultiSelect("Choose what to edit", color);

        if (toEdit.Contains(Enums.EditContact.surname))
            edited.Surname = UserInput.GetSurname();
        if (toEdit.Contains(Enums.EditContact.lastname))
            edited.Lastname = UserInput.GetLastName();
        if (toEdit.Contains(Enums.EditContact.email))
            edited.Email = UserInput.GetEmail();
        if (toEdit.Contains(Enums.EditContact.phoneNumber))
            edited.PhoneNumber = UserInput.GetPhoneNumber();

        Displayer.PrintTable(edited, "Edited Contact", color);

        if (AnsiConsole.Confirm($"[{color}]Confirm the changes?[/]"))
        {
            selection.Surname = edited.Surname;
            selection.Lastname = edited.Lastname;
            selection.Email = edited.Email;
            selection.PhoneNumber = edited.PhoneNumber;

            SaveChanges(db);
            AnsiConsole.MarkupLine($"The contact has been [green]sucessfully[/] [{color}]edited.[/]");
        }
        else
            AnsiConsole.MarkupLine($"The changes have been discarded.");

        Displayer.GoBackPressKey();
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
                    List<Contact> searchResult = SearchContacts(db);
                    if (searchResult.Count() == 0)
                        break;

                    selection = ChoicesPrompt.MultiSelect(searchResult, $"Results", color);
                    if (selection.Any(c => c.IdContact == -1))
                        break;

                    DeletionConfirmationFlow(selection, color, db);
                    break;

                case Enums.SubMenuChoice.viewAll:
                    contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();

                    selection = ChoicesPrompt.MultiSelect(contacts, $"Select the contacts to [{color}]delete[/]:", color);
                    if (selection.Any(c => c.IdContact == -1))
                        break;

                    DeletionConfirmationFlow(selection, color, db);
                    break;

                case Enums.SubMenuChoice.deleteAll:
                    AnsiConsole.MarkupLine($"[{color}]! Danger Zone ![/]\n");
                    AnsiConsole.MarkupLine("You are about to delete all data in your Phonebook.");
                    if (AnsiConsole.Confirm($"Do you want to [{color}]delete all[/] you contacts?"))
                        if (AnsiConsole.Confirm($"This action [{color}]cannot be cancelled[/]. Confirm?"))
                        {
                            try
                            {
                                db.Contacts.Where(c => c.IdContact != -1).ExecuteDelete();
                            }
                            catch (DbUpdateException)
                            {
                                if (!RetryDBUpdateError("We could not save the changes. The database is unreachable."))
                                    throw;
                            }


                            AnsiConsole.MarkupLine($"[green]The contacts have been deleted.[/]");

                            Displayer.GoBackPressKey();
                            return;
                        }
                    break;

                case Enums.SubMenuChoice.exit:
                    return;
            }
            if (QueryContacts(db).Count() == 0)
                break;
        }
    }

    private void DeletionConfirmationFlow(List<Contact> selection, Color color, PhonebookContext db)
    {
        Displayer.PrintTable(selection, "Contacts to Delete", color);

        if (AnsiConsole.Confirm($"Are you sure you want to [{color}]delete[/] the selection?"))
        {
            foreach (Contact c in selection)
                db.Remove(c);
            SaveChanges(db);
            AnsiConsole.MarkupLine($"The contacts have been [green]sucessfully[/] [{color}]deleted.[/]");
        }
    }

    private List<Contact> SearchContacts(PhonebookContext db)
    {
        var contacts = QueryContacts(db).ToList();

        string keyword = AnsiConsole.Ask<string>("Enter a search term:");
        List<Contact> searchResult = ContactSearch.Keyword(contacts, keyword);

        if (searchResult.Count() == 0)
        {
            AnsiConsole.MarkupLine("No results found.");
            Displayer.GoBackPressKey();
        }

        return searchResult;
    }
}