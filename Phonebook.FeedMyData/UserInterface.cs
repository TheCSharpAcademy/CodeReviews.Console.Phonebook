using CodingTracker;
using Microsoft.EntityFrameworkCore;
using Phonebook.Data;
using Spectre.Console;

namespace Phonebook;

internal class UserInterface
{
    private DbContextOptions<PhonebookContext> _dbOptions;

    public UserInterface(DbContextOptions<PhonebookContext> dbOptions)
    {
        _dbOptions = dbOptions;
    }

    public void MainMenu()
    {
        using var context = new PhonebookContext(_dbOptions);

        while (true)
        {
            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<Enums.MenuChoice>()
                .Title("What do want to do?")
                .UseConverter(choice => choice.GetDisplayName())
                .AddChoices(Enum.GetValues<Enums.MenuChoice>()));

            switch (selection)
            {
                case Enums.MenuChoice.viewItems:
                    ViewAll();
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

    }

    private void AddItem()
    {

    }

    private void EditItem()
    {

    }

    private void DeleteItem()
    {

    }
}