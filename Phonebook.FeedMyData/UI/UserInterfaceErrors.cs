using Spectre.Console;

namespace Phonebook;

internal partial class UserInterface
{
    internal static void ShowFatalError(string message)
    {
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }
}