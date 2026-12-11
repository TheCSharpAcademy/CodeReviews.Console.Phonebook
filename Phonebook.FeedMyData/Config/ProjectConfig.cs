using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Phonebook.Data;

namespace Phonebook.Config;

internal static class ProjectConfig
{
    public static readonly IConfigurationRoot Configuration =
            new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

    public static readonly string ConnectionString =
        Configuration.GetConnectionString("tcsa")
            ?? throw new InvalidOperationException("Connection string 'tcsa' is missing.");

    public static readonly DbContextOptions<PhonebookContext> ContextOptions =
        new DbContextOptionsBuilder<PhonebookContext>()
                .UseSqlServer(
                    ConnectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null))
                .Options;
}