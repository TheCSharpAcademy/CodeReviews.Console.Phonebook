using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using Phonebook.Data;
using Phonebook.UI;
using Phonebook.DTO;
using Phonebook.Services;
using Phonebook.Extensions;

namespace Phonebook;

internal partial class UserInterface
{
    private readonly DbContextOptions<PhonebookContext> _contextOptions;

    public UserInterface(DbContextOptions<PhonebookContext> contextOptions)
    {
        _contextOptions = contextOptions;
    }

    public void MainMenu()
    {
        while (true)
        {
            Displayer.CleanUI();

            using var db = new PhonebookContext(_contextOptions);
            Enums.MenuChoice[] choices;

            choices = QueryContacts(db).Count == 0
                ? choices = [Enums.MenuChoice.addFirstContact,
                            Enums.MenuChoice.exit]

                : choices = [Enums.MenuChoice.viewItems,
                            Enums.MenuChoice.searchItems,
                            Enums.MenuChoice.manageContact,
                            Enums.MenuChoice.manageCategories,
                            Enums.MenuChoice.exit];

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.MenuChoice>()
                .Title("What do you want to do?")
                .UseConverter(choice => choice.GetDisplayName())
                .AddChoices(choices));

            switch (selection)
            {
                case Enums.MenuChoice.addFirstContact:
                    AddContact();
                    break;

                case Enums.MenuChoice.viewItems:
                    ViewContacts();
                    break;

                case Enums.MenuChoice.searchItems:
                    MenuSearch();
                    break;

                case Enums.MenuChoice.manageContact:
                    CrudMenuSelector(Enums.ObjectType.contact);
                    break;

                case Enums.MenuChoice.manageCategories:
                    CrudMenuSelector(Enums.ObjectType.category);
                    break;

                case Enums.MenuChoice.exit:
                    return;
            }
        }
    }

    private void CrudMenuSelector(Enums.ObjectType type)
    {
        while (true)
        {
            Displayer.CleanUI();

            var db = new PhonebookContext(_contextOptions);
            bool isContact = type == Enums.ObjectType.contact;
            bool hasItems = isContact
                    ? QueryOneContact(db) is not null
                    : QueryCategoryWithoutDefault(db).Count != 0;

            var choices = hasItems
                    ? Enum.GetValues<Enums.CrudMenuChoice>()
                    : [Enums.CrudMenuChoice.addItem, Enums.CrudMenuChoice.mainMenu];

            var selection = ChoicesPrompt.CrudMenuSelect(
                isContact ? "Contact" : "Category",
                choices);

            switch (selection)
            {
                case Enums.CrudMenuChoice.viewItem:
                    if (isContact) ViewContacts(); else ViewCategories();
                    break;
                case Enums.CrudMenuChoice.addItem:
                    if (isContact) AddContact(); else AddCategory();
                    break;
                case Enums.CrudMenuChoice.editItem:
                    if (isContact) EditContact(); else EditCategory();
                    break;
                case Enums.CrudMenuChoice.deleteItem:
                    if (isContact) DeleteContact(); else DeleteCategory();
                    break;
                case Enums.CrudMenuChoice.mainMenu:
                    return;
            }
        }
    }

    private void ViewContacts()
    {
        using var db = new PhonebookContext(_contextOptions);
        List<Contact> contacts = QueryContacts(db).OrderBy(c => c.Lastname).ToList();
        Displayer.PrintTable(
            ContactMapper.MapToDTO(contacts),
            "Contacts",
             Color.MediumPurple);

        Displayer.GoBackPressKey();
    }

    private void ViewCategories()
    {
        using var db = new PhonebookContext(_contextOptions);
        List<Category> categories = QueryCategory(db).OrderBy(c => c.Name).ToList();

        AnsiConsole.MarkupLine("[MediumPurple]Categories[/]\n");

        int i = 1;
        foreach (Category c in categories)
        { AnsiConsole.WriteLine(i + ". " + c.Name); i++; }

        AnsiConsole.WriteLine("---");
        Displayer.GoBackPressKey();
    }

    private void MenuSearch()
    {
        Color color = Color.MediumPurple;
        AnsiConsole.MarkupLine($"[{color}]... Search ...[/]\n");

        using var db = new PhonebookContext(_contextOptions);

        List<Contact> searchResult = SearchContacts(db);
        if (searchResult.Count() == 0)
            return;

        Displayer.PrintTable(
            ContactMapper.MapToDTO(searchResult),
            "Result",
            color);
        Displayer.GoBackPressKey();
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