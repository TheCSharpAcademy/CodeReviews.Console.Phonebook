using Phonebook.Config;
using Phonebook.Data;
using Microsoft.EntityFrameworkCore;

namespace Phonebook;

public class Program
{
    static void Main(string[] args)
    {
        using var context = new PhonebookContext(ProjectConfig.ContextOptions);
        context.Database.Migrate();

        UserInterface UI = new(ProjectConfig.ContextOptions);
        UI.CallMenu();
    }
}