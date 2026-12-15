using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PhoneBook.Data;
using PhoneBook.Services;
using PhoneBook.UI;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Missing connection string 'DefaultConnection' in appsettings.json.");

var options = new DbContextOptionsBuilder<PhoneBookContext>()
    .UseSqlServer(connectionString)
    .Options;

var context = new PhoneBookContext(options);
await context.Database.MigrateAsync();

var repository = new PhoneBookRepository(options);
var service = new PhoneBookService(repository);
var emailSender = new EmailSender(configuration);
var menuHandler = new MenuHandler(service, emailSender);

await menuHandler.RunAsync();