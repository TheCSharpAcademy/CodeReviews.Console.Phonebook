using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using Phonebook.Data;
using Phonebook.UI;
using Phonebook.DTO;

namespace Phonebook;

internal partial class UserInterface
{
    private void DeleteContact()
    {
        Color color = Color.Red;

        Displayer.CleanUI();
        AnsiConsole.MarkupLine($"[{color}][bold]x Delete Contact x[/][/]\n");

        List<Contact> contacts;
        List<Contact> selection;
        using var db = new PhonebookContext(_contextOptions);

        Enums.CrudSubMenuChoice[] choices = Enum.GetValues<Enums.CrudSubMenuChoice>();
        Enums.CrudSubMenuChoice menuSelection = ChoicesPrompt.SingleSelect(choices, "Choose an action", color);

        switch (menuSelection)
        {
            case Enums.CrudSubMenuChoice.viewAll:
                contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();
                selection = ChoicesPrompt.MultiSelect(contacts, $"Select the contacts to [{color}]delete[/]:", color);
                if (selection.Any(c => c.IdContact == -1))
                    break;
                DeleteContactConfirmation(selection, color, db);
                break;

            case Enums.CrudSubMenuChoice.searchFilter:
                List<Contact> searchResult = SearchContacts(db);
                if (searchResult.Count() == 0)
                    break;
                selection = ChoicesPrompt.MultiSelect(searchResult, $"Results", color);
                if (selection.Any(c => c.IdContact == -1))
                    break;
                DeleteContactConfirmation(selection, color, db);
                break;

            case Enums.CrudSubMenuChoice.deleteAll:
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

            case Enums.CrudSubMenuChoice.exit:
                return;
        }
    }

    private void DeleteContactConfirmation(List<Contact> selection, Color color, PhonebookContext db)
    {
        Displayer.PrintTable(
            ContactMapper.MapToDTO(selection),
            "Contacts to Delete",
            color);

        if (AnsiConsole.Confirm($"Are you sure you want to [{color}]delete[/] the selection?"))
        {
            foreach (Contact c in selection)
                db.Remove(c);
            SaveChanges(db);
            AnsiConsole.MarkupLine($"The contacts have been [green]sucessfully[/] [{color}]deleted.[/]");
        }
        Displayer.GoBackPressKey();
    }

    private void DeleteCategory()
    {
        Color color = Color.Red;

        Displayer.CleanUI();
        AnsiConsole.MarkupLine($"[{color}][bold]x Delete Category x[/][/]\n");

        using var db = new PhonebookContext(_contextOptions);
        List<Category> categories = QueryCategoryWithoutDefault(db).OrderBy(c => c.Name).ToList();

        List<Category> selection = ChoicesPrompt.MultiSelect(categories, $"Select the category to [{color}]delete[/]:", color);
        if (selection.Any(c => c.IdCategory == -1))
            return;

        AnsiConsole.MarkupLine($"[{color}]Contacts to Delete[/]");
        foreach (Category c in selection)
            AnsiConsole.WriteLine(c.Name);

        AnsiConsole.WriteLine();
        if (AnsiConsole.Confirm($"Are you sure you want to [{color}]delete[/] the selection? This will [{color}]delete all linked contacts.[/]"))
        {
            foreach (Category c in selection)
                db.Remove(c);
            SaveChanges(db);
            AnsiConsole.MarkupLine($"The categories have been [green]sucessfully[/] [{color}]deleted.[/]");
        }

        else
        {
            AnsiConsole.MarkupLine($"The operation has been cancelled.");
        }

        Displayer.GoBackPressKey();
    }
}