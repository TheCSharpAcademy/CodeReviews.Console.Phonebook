using Phonebook.Config;
using Phonebook.Data;
using Microsoft.EntityFrameworkCore;

namespace Phonebook;

public class Program
{
    static void Main(string[] args)
    {
        using var context = new PhonebookContext(ProjectConfig.ContextOptions);

        try
        {
            context.Database.Migrate();
            UserInterface ui = new(ProjectConfig.ContextOptions);
            ui.CallMenu();
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            UserInterface.ShowFatalError(
                "The database is unavailable. Check the connection and try again.");
        }
    }
}