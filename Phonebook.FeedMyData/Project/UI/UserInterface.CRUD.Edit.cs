using Spectre.Console;
using Phonebook.Data;
using Phonebook.UI;
using Phonebook.DTO;

namespace Phonebook;

internal partial class UserInterface
{
    private void EditContact()
    {
        Color color = Color.Blue;

        Displayer.CleanUI();
        AnsiConsole.MarkupLine($"[{color}][bold] * Edit Contact *[/][/]\n");

        List<Contact> contacts;
        Contact selection;
        using var db = new PhonebookContext(_contextOptions);

        Enums.CrudSubMenuChoice[] choices = [Enums.CrudSubMenuChoice.viewAll, Enums.CrudSubMenuChoice.searchFilter, Enums.CrudSubMenuChoice.exit];
        Enums.CrudSubMenuChoice menuSelection = ChoicesPrompt.SingleSelect(choices, "Choose an action", color);

        switch (menuSelection)
        {
            case Enums.CrudSubMenuChoice.viewAll:
                contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();
                selection = ChoicesPrompt.SingleSelect(contacts, $"Select the contact to [{color}]edit[/]:", color);
                if (selection.IdContact == -1)
                    break;
                EditContactFlow(selection, color, db);
                break;

            case Enums.CrudSubMenuChoice.searchFilter:
                List<Contact> searchResult = SearchContacts(db);
                if (searchResult.Count() == 0)
                    break;
                selection = ChoicesPrompt.SingleSelect(searchResult, $"Results", color);
                if (selection.IdContact == -1)
                    break;
                EditContactFlow(selection, color, db);
                break;

            case Enums.CrudSubMenuChoice.exit:
                return;
        }
    }

    private void EditContactFlow(Contact selection, Color color, PhonebookContext db)
    {
        Displayer.PrintTable(
            ContactMapper.MapToDTO(selection),
            "Selected Contact",
            Color.White);

        Contact edited = new Contact
        {
            Surname = selection.Surname,
            Lastname = selection.Lastname,
            Email = selection.Email,
            PhoneNumber = selection.PhoneNumber,
            Category = selection.Category
        };
        List<Enums.EditContact> toEdit = ChoicesPrompt.MultiSelect("Choose what to edit", color);
        if (toEdit == null)
            return;
        if (toEdit.Contains(Enums.EditContact.surname))
            edited.Surname = UserInput.GetSurname();
        if (toEdit.Contains(Enums.EditContact.lastname))
            edited.Lastname = UserInput.GetLastName();
        if (toEdit.Contains(Enums.EditContact.email))
            edited.Email = UserInput.GetEmail();
        if (toEdit.Contains(Enums.EditContact.phoneNumber))
            edited.PhoneNumber = UserInput.GetPhoneNumber();
        if (toEdit.Contains(Enums.EditContact.category))
            edited.Category = GetCategory(color, db);

        Displayer.PrintTable(
            ContactMapper.MapToDTO(edited),
            "Edited Contact",
            color);

        if (AnsiConsole.Confirm($"[{color}]Confirm the changes?[/]"))
        {
            selection.Surname = edited.Surname;
            selection.Lastname = edited.Lastname;
            selection.Email = edited.Email;
            selection.PhoneNumber = edited.PhoneNumber;
            selection.Category = edited.Category;

            SaveChanges(db);
            AnsiConsole.MarkupLine($"The contact has been [green]sucessfully[/] [{color}]edited.[/]");
        }
        else
            AnsiConsole.MarkupLine($"The changes have been discarded.");

        Displayer.GoBackPressKey();
    }

    private void EditCategory()
    {
        Color color = Color.Blue;

        Displayer.CleanUI();
        AnsiConsole.MarkupLine($"[{color}][bold] * Edit Category *[/][/]\n");

        using var db = new PhonebookContext(_contextOptions);
        List<Category> categories = QueryCategoryWithoutDefault(db).OrderBy(c => c.Name).ToList();

        Category selection = ChoicesPrompt.SingleSelect(categories, $"Select the category to [{color}]edit[/]:", color);
        if (selection.IdCategory == -1)
            return;

        string edited = UserInput.GetCategoryName();
        if (AnsiConsole.Confirm("Confirm the edit?"))
        {
            selection.Name = edited;
            SaveChanges(db);
            AnsiConsole.MarkupLine($"The category has been [green]sucessfully[/] [{color}]edited.[/]");

        }
        else
            AnsiConsole.MarkupLine($"[red]The change has been discarded.[/]");

        Displayer.GoBackPressKey();
    }
}