using CodingTracker;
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

    public void MainMenu()
    {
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
        //using (var context = new PhonebookContext(_contextOptions))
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