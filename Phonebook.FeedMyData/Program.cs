using Phonebook.Config;

namespace Phonebook;

public class Program
{
    static void Main(string[] args)
    {
        UserInterface UI = new(ProjectConfig.ContextOptions);
        Seeder seeder = new(ProjectConfig.ContextOptions);

        seeder.Seed(20);
        UI.CallMenu();
    }
}