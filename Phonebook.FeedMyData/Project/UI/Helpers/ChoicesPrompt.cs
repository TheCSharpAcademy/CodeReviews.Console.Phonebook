using Spectre.Console;
using Phonebook.Services;
using Phonebook.Extensions;

namespace Phonebook.UI;

internal class ChoicesPrompt
{
    internal static List<Contact> MultiSelect(List<Contact> contacts, string title, Color color)
    {
        AnsiConsole.WriteLine();

        Contact empty = new();
        empty.IdContact = -1;

        var selection = AnsiConsole.Prompt(
        new MultiSelectionPrompt<Contact>()
        .Title($"[{color}]{title}[/]")
        .HighlightStyle(color)
        .InstructionsText($"[grey](Press <space> to toggle, <enter> to confirm, <escape> to cancel)[/]")
        .UseConverter(entry => ContactFormatter.Truncated(entry))
        .PageSize(20)
        .AddChoices(contacts)
        .AddCancelResult(empty));

        return selection;
    }

    internal static List<Category> MultiSelect(List<Category> categories, string title, Color color)
    {
        AnsiConsole.WriteLine();

        Category empty = new();
        empty.IdCategory = -1;

        var selection = AnsiConsole.Prompt(
        new MultiSelectionPrompt<Category>()
        .Title($"[{color}]{title}[/]")
        .HighlightStyle(color)
        .InstructionsText($"[grey](Press <space> to toggle, <enter> to confirm, <escape> to cancel)[/]")
        .UseConverter(entry => entry.Name)
        .PageSize(20)
        .AddChoices(categories)
        .AddCancelResult(empty));

        return selection;
    }

    internal static List<Enums.EditContact> MultiSelect(string title, Color color)
    {
        AnsiConsole.WriteLine();

        var selection = AnsiConsole.Prompt(
        new MultiSelectionPrompt<Enums.EditContact>()
        .Title($"[{color}]{title}[/]")
        .HighlightStyle(color)
        .InstructionsText($"[grey](Press <space> to toggle, <enter> to confirm, <escape> to cancel)[/]")
        .UseConverter(entry => entry.GetDisplayName())
        .PageSize(10)
        .AddChoices(Enum.GetValues<Enums.EditContact>())
        .AddCancelResult());

        return selection;
    }

    internal static Enums.CrudSubMenuChoice SingleSelect(Enums.CrudSubMenuChoice[] choices, string title, Color color)
    {
        var selection = AnsiConsole.Prompt(
        new SelectionPrompt<Enums.CrudSubMenuChoice>()
        .PageSize(20)
        .HighlightStyle(color)
        .UseConverter(entry => entry.GetDisplayName())
        .AddChoices(choices));

        return selection;
    }

    internal static Contact SingleSelect(List<Contact> contacts, string title, Color color)
    {
        AnsiConsole.WriteLine();

        Contact empty = new();
        empty.IdContact = -1;

        var selection = AnsiConsole.Prompt(
        new SelectionPrompt<Contact>()
        .PageSize(20)
        .Title($"[{color}]{title}[/]")
        .HighlightStyle(color)
        .UseConverter(entry => ContactFormatter.Truncated(entry))
        .AddChoices(contacts)
        .AddCancelResult(empty));

        return selection;
    }

    internal static Category SingleSelect(List<Category> categories, string title, Color color)
    {
        AnsiConsole.WriteLine();

        Category empty = new();
        empty.IdCategory = -1;

        var selection = AnsiConsole.Prompt(
        new SelectionPrompt<Category>()
        .PageSize(20)
        .Title($"[{color}]{title}[/]")
        .HighlightStyle(color)
        .UseConverter(entry => entry.Name)
        .AddChoices(categories)
        .AddCancelResult(empty));

        return selection;
    }

    internal static Enums.CrudMenuChoice CrudMenuSelect(string itemType, Enums.CrudMenuChoice[] choices)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<Enums.CrudMenuChoice>()
            .Title($"[yellow]Manage {itemType}[/]")
            .HighlightStyle(Color.Yellow)
            .UseConverter(choice => choice.GetDisplayName())
            .AddChoices(choices));
    }
}