using Phonebook.Config;
using Phonebook.Data;
using Microsoft.EntityFrameworkCore;

namespace Phonebook;

public class Program
{
    static void Main(string[] args)
    {
        using var context = new PhonebookContext(ProjectConfig.ContextOptions);

        while (true)
        {
            try
            {
                context.Database.Migrate();
                UserInterface ui = new(ProjectConfig.ContextOptions);
                ui.MainMenu();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (!UserInterface.RetryFatalError(
                    $"{ex.Message}\nThe database is unavailable. Check the connection and try again (5 times max)."))
                    break;
            }
        }
    }
}