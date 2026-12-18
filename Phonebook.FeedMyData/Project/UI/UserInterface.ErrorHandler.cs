using Spectre.Console;

namespace Phonebook;

internal partial class UserInterface
{
    internal static bool RetryFatalError(string message)
    {
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
        return AnsiConsole.Confirm("Press 'y' to retry, or 'n' to quit");
    }

    internal static bool RetryDBUpdateError(string message)
    {
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
        return AnsiConsole.Confirm("Press 'y' to retry, or 'n' to cancel operation");
    }
}