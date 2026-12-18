# Phonebook

Manage your own phonebook.
Console based Menu application to learn EFCore.

## How to setup

- Have Docker installed 
- Have SQL Server Management Studio or MSSQL extension installed
(Since it's an EF Core project it should work with any other DB too)
- Update the connection string:
    -- Create "TCSA" db; In "appsettings.json" update the connection string to your prefered database. The current setup use "TCSA" as the db. Create in your db a DB named "TCSA" to test.
    -- Change db Name : Otherwise change the database name in "appsettings.json" and in "Config/ProjectConfig.cs"
    "public static readonly string ConnectionString =
        Configuration.GetConnectionString("YourDBName")"
    Empty the migrations folder
    Do the following cli commands in the "Project" folder ->
    (optionnal : dotnet tool install --global dotnet-ef --version 11.0.0)
    dotnet ef migrations add Create
    dotnet ef database update
- This should be it.

## Given Requirements:

[Requirements marked as skipped have been skipped]

* This is an application where you should record contacts with their phone numbers.
* Users should be able to Add, Delete, Update and Read from a database, using the console.
* You need to use Entity Framework. ADO.NET, Dapper and any other ORM aren't allowed.
* Your code should contain a base Contact class with at least name, email and phone number properties.
* You should validate e-mails and phone numbers and let the user know what formats are expected.
* Make sure you handle errors so the app doesn't crash unexpectedly in case EF or the database have problems.
* You should use Code-First Approach, which means EF will create the database schema for you.
* You should seed data using Entity Framework so the user has some contacts to start with.
* Include a README with instructions on how to run the project, what the app does, how it works, and your architectural choices. Most importantly, include clear setup and run instructions and a reflection on your development experience, written in your own words.

Challenges
Skipped - Create a functionality that allows users to add the contact's e-mail address and send an e-mail message from the app.
Skipped - What if you want to send not only e-mails but SMS?
* Expand the app by creating categories of contacts (i.e. Family, Friends, Work, etc).
* Create a unit tests project and test your validation methods. Pass several invalid and valid inputs to make sure your validation works as expected.

## Features

- CRUD DB function with Foreign Keys and EF Core
- Console based UI using Spectre.Console

## NuGet used
- Microsoft.EntityFrameworkCore (Design, Proxies, SqlSever) [Respectively For "ContextFactory.cs", and using ".UseLazyLoadingProxies()"]
- Microsoft.Extensions.Configuration (Json) [For "Appsettings.json"]
- libphonenumber [For Phone validation]
- Spectre.Console [For UI]

## How it works
- Program.cs 
    - Create a dbContext that call "ProjectConfig.cs"
    - Applies migration to get the db ready
    - Pass the db to the UI
- Projectconfig.cs 
    - Contains the link to the connection string (through Appsettings.json) 
    - Create the db Context option builder telling the app use SQL Server, lazy loading (for LINQ to look into navigation property) and it allows to do some dependency injection.
    [It might be unusual to have 'DbContextOptionsBuilder' outside of its context, but it allows to the whole setup to run with One Line in Program.cs]
- Data/PhonebookContext.cs
    - Create the tables in a "Phonebook" schema
    - Create the relationship between the "contacts" and "categories" tables
    - Create a default entity category, that "UserInterface.cs" should not alter (it's not so robust, since UserInterface could delete it)
    - Seed the app (the data are wrapped up in a modelBuilder.extension for readability)
- UI
    - "UserInterface.cs" Is splitted in many smaller files for readability
    - "UserInterface.DBOperations.cs" do try catch on Query and Saves to the db. It could/should have been put into a dedicated class.
    - "Displayer.cs" to print tables and visual helpers.
    - "ChoicesPrompt.cs" return Spectre.Console prompts

Everything else should be straight forward (Validation, model, services...)

## Challenges
Adding the category table when the UI was already done was a puzzle. 
There was a lot to think about, to design, to reorganize, and to rewrite.
Otherwise getting used to the new logic of an ORM takes times.
If the CRUD commands and Linq query are straight forward, the rest isn't that much (Migrations, ContextFactory, OnModelCreating etc.).

## Lessons Learned
- Discovering the world of EFCore. 
- Consolidating my skills and base knowledge in C#.

## Areas to Improve
- I'll need a few project with EFcore to get warm with the configuration.
- I'm scared of "migration", especially in lived database. 
	
## Resources Used
	
- [Microsoft Docs] https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app?tabs=netcore-cli
- Some Medium Articles
- https://www.learnentityframeworkcore.com/
- Copilot for mentoring and filling the gap between tutorials and what I had in mind.

