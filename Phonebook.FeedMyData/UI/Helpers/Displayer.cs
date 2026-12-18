using Phonebook.DTO;
using Spectre.Console;

namespace Phonebook.UI;

internal class Displayer
{
    internal static void PrintTable(List<ContactDTO> tableData, string title, Color color)
    {
        AnsiConsole.WriteLine();

        var table = new Table()
            .Title($"[{color}]{title}[/]")
            .AddColumn("Last Name")
            .AddColumn("Surname")
            .AddColumn("Email")
            .AddColumn("Phone Number")
            .AddColumn("Category");

        foreach (var entry in tableData)
            table.AddRow(
                entry.Lastname,
                entry.Surname,
                entry.Email,
                entry.PhoneNumber,
                entry.CategoryName);

        AnsiConsole.Write(table);
    }

    internal static void PrintTable(ContactDTO entry, string title, Color color)
    {
        AnsiConsole.WriteLine();

        var table = new Table()
            .Title($"[{color}]{title}[/]")
            .AddColumn("Last Name")
            .AddColumn("Surname")
            .AddColumn("Email")
            .AddColumn("Phone Number")
            .AddColumn("Category");

        table.AddRow(
            entry.Lastname,
            entry.Surname,
            entry.Email,
            entry.PhoneNumber,
            entry.CategoryName);

        AnsiConsole.Write(table);
    }

    internal static void GoBackPressKey(string message = "Press any key to go back.")
    {
        AnsiConsole.MarkupLine($"[grey]{message}[/]");
        Console.ReadKey();
    }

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