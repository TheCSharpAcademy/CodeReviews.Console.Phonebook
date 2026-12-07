using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Phonebook.Data;

namespace Phonebook;

public class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false)
        .Build();

        var tcsaConnectionString = GetRequiredConnectionString(configuration, "tcsa");
        var dbContextOptions = new DbContextOptionsBuilder<PhonebookContext>()
            .UseSqlServer(tcsaConnectionString)
            .Options;

        UserInterface UI = new(dbContextOptions);
        Seeder seeder = new(dbContextOptions);

        await seeder.Seed(20);
        UI.MainMenu();
    }

    private static string GetRequiredConnectionString(IConfiguration configuration, string name)
    {
        return configuration.GetConnectionString(name)
                ?? throw new InvalidOperationException($"Connection string '{name}' is missing.");
    }
}