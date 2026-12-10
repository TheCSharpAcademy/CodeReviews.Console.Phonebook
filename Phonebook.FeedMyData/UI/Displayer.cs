using Spectre.Console;

namespace Phonebook;

internal class Displayer
{
    internal static void PrintTable(List<Contact> tableData, string title, Color color)
    {
        AnsiConsole.WriteLine();

        var table = new Table()
            .Title($"[{color}]{title}[/]")
            .AddColumn("Last Name")
            .AddColumn("Surname")
            .AddColumn("Email")
            .AddColumn("Phone Number");

        foreach (var entry in tableData)
            table.AddRow(
                entry.Lastname,
                entry.Surname,
                entry.Email,
                entry.PhoneNumber);

        AnsiConsole.Write(table);
    }

    internal static void PrintTable(Contact entry, string title, Color color)
    {
        AnsiConsole.WriteLine();

        var table = new Table()
            .Title($"[{color}]{title}[/]")
            .AddColumn("Last Name")
            .AddColumn("Surname")
            .AddColumn("Email")
            .AddColumn("Phone Number");

        table.AddRow(
            entry.Lastname,
            entry.Surname,
            entry.Email,
            entry.PhoneNumber);

        AnsiConsole.Write(table);
    }

    internal static void GoBackPressKey()
    {
        AnsiConsole.MarkupLine("[grey]Press any key to go back.[/]");
        Console.ReadKey();
    }
    // internal static void PrintTitleAndInstructions()
    // {
    //     Console.Clear();
    //     Panel panel = new Panel("[blue]Drinks Menu[/]")
    //                 .BorderColor(Color.Blue);
    //     AnsiConsole.Write(panel);
    //     AnsiConsole.WriteLine();
    //     AnsiConsole.MarkupLine("[grey]Press [Grey66]'escape'[/] to go back any time.[/]");
    //     AnsiConsole.MarkupLine("[grey]Pressing 'escape' on the main menu will quit.[/]");
    //     AnsiConsole.WriteLine();
    // }

    // internal static void CleanConsole()
    // {
    //     Console.Clear();
    // }

    internal static void PrintTitle()
    {
        AnsiConsole.MarkupLine("[white]Phonebook :)[/]");
        AnsiConsole.MarkupLine("[white]------------[/]\n");
    }

    internal static void CleanUI()
    {
        Console.Clear();
        PrintTitle();
    }
}