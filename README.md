# Phonebook

Phonebook is a console-based contact management application with an interactive terminal menu. It supports creating and managing contacts and categories, viewing saved contacts, and sending plain-text emails through an SMTP server.

## Features

- Create, view, update, and delete contacts
- Validate contact names, email addresses, and Spanish phone numbers
- Prevent duplicate email addresses
- Create, view, rename, and delete contact categories
- Automatically move contacts to **Uncategorized** when their category is deleted
- Send plain-text emails through SMTP
- Store application data in SQL Server
- Include starter categories and contacts through database migrations

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, or another SQL Server instance configured in `appsettings.json`
- An SMTP server for the **Send an email** feature

## Setup

1. Clone or download the repository:

```bash
git clone [<repository-url>](https://github.com/Thikoon24/CodeReviews.Console.Phonebook.git)
cd CodeReviews.Console.Phonebook
```

2. Confirm that the SQL Server connection string in `PhoneBook.Thikoon24/PhoneBook/appsettings.json` points to an available SQL Server instance. The included configuration uses SQL Server LocalDB.

3. Configure an SMTP server in the `Email` section of `appsettings.json` if you intend to send emails.

4. Run the application:

```bash
dotnet run --project PhoneBook.Thikoon24/PhoneBook/PhoneBook.csproj
```

You can also open `PhoneBook.Thikoon24/PhoneBook.slnx` in Visual Studio and run the project using the start button.

## Configuration

The `ConnectionStrings:DefaultConnection` setting in `PhoneBook.Thikoon24/PhoneBook/appsettings.json` configures the SQL Server connection. The default value targets SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PhoneBookDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change this connection string if you want to use a different SQL Server instance. On startup, the application applies its Entity Framework Core migrations, creating and updating the configured database when needed.

Email delivery is configured with these settings:

```json
{
  "Email": {
	"SmtpHost": "localhost",
	"SmtpPort": 1025,
	"From": "phonebook@localhost"
  }
}
```

The included settings expect a local SMTP server on port `1025`. Update `SmtpHost`, `SmtpPort`, and `From` to match your SMTP provider or local mail-testing tool.

## How It Works

At startup, the application loads `appsettings.json`, applies the Entity Framework Core migrations, and seeds starter categories and contacts. The terminal menu provides options to create contacts, manage contacts and categories, send email, and exit.

A contact contains a name, email address, phone number, and category. Names and email addresses are validated before they are saved, and phone numbers are validated for Spain using libphonenumber. Email addresses must also be unique.

Categories make it possible to organize contacts. The default **Uncategorized** category cannot be selected as a custom category. Deleting another category moves all contacts assigned to it into **Uncategorized**.

The email option asks for a recipient, subject, and message, then sends the message through the SMTP server configured in `appsettings.json`.

## Testing

Run the MSTest project:

```bash
dotnet test PhoneBook.Thikoon24/PhoneBook.Tests/PhoneBook.Tests.csproj
```

The test project currently covers name, email, and phone-number validation behavior.

## Development Challenges

- Setting up SQL Server LocalDB and Entity Framework Core migrations required learning how the application context, migrations, and repository should fit together.
- Validating user input for names, email addresses, and international-style phone numbers required combining application validation with the libphonenumber library.
- Keeping category deletion safe was a key concern, since deleting a category must not leave contacts with an invalid category reference.
- Implementing SMTP email sending required configuring MailKit and handling host, port, sender address, subject, and message content as application settings.
