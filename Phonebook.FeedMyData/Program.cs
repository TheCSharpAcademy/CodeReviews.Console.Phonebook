using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Phonebook.Data;

namespace Phonebook;

public class Program
{
    static async Task Main(string[] args)
    {
        UserInterface UI = new(ProjectConfig.ContextOptions);
        Seeder seeder = new(ProjectConfig.ContextOptions);

        await seeder.Seed(20);
        UI.MainMenu();
    }

    private static string GetRequiredConnectionString(IConfiguration configuration, string name)
    {
        return configuration.GetConnectionString(name)
                ?? throw new InvalidOperationException($"Connection string '{name}' is missing.");
    }
}