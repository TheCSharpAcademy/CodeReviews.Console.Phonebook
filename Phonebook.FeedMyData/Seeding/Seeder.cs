using Microsoft.EntityFrameworkCore;
using Phonebook.Data;

namespace Phonebook;

internal class Seeder
{
    private string csvPathNames = Path.Combine(
                                    AppContext.BaseDirectory,
                                    @"Seeding\Source\InternationalNames.csv");
    private string csvPathCountryCodes = Path.Combine(
                                AppContext.BaseDirectory,
                                @"Seeding\Source\CountryCode.csv");
    private string csvPathDomains = Path.Combine(
                            AppContext.BaseDirectory,
                            @"Seeding\Source\CommonDomains.csv");

    private record InternationalNames(string SurName, string LastName);

    DbContextOptions<PhonebookContext> _dbOptions;

    public Seeder(DbContextOptions<PhonebookContext> dbOptions)
    {
        _dbOptions = dbOptions;
    }

    public void Seed(int seedingSize = 20)
    {
        using (var db = new PhonebookContext(_dbOptions))
        {
            if (db.Contacts.Count() != 0)
                return;
        }

        Random rand = new();
        List<InternationalNames> names = GetInternationalNames();
        List<string> countryCode = GetCountryCode();
        List<string> domains = GetDomains();

        using (var db = new PhonebookContext(_dbOptions))
        {
            for (int i = 0; i < seedingSize; i++)
            {
                string surname = names[rand.Next(1, names.Count - 1)].SurName;
                string lastname = names[rand.Next(1, names.Count - 1)].LastName;
                string phoneNumber = countryCode[rand.Next(1, countryCode.Count - 1)] + " ";
                for (int j = 1; j <= 11; j++)
                {
                    phoneNumber = phoneNumber + rand.Next(0, 10);
                    if (j % 3 == 0 && j != 10)
                        phoneNumber = phoneNumber + " ";
                }
                string email = GenerateEmail(surname, lastname, domains);

                db.Add(new Contact(surname, lastname, phoneNumber, email));
            }
            db.SaveChanges();
        }
    }

    private string GenerateEmail(string surname, string lastname, List<string> domains)
    {
        Random diceRoll = new();
        bool surnameFirst;
        string[] separators = [".", ".", ".", "-", "_", ""];
        string domain = domains[diceRoll.Next(1, domains.Count - 1)];
        string number = "";

        // truncate surname
        if (diceRoll.Next(1, 7) <= 2)
        {
            if (diceRoll.Next(1, 3) == 1)
                surname = surname.Substring(0, 3);
            else if (diceRoll.Next(1, 3) == 1)
                surname = surname.Substring(0, 1);
            else
                surname = surname.Substring(0, 0);
        }
        // truncate lastname
        if (diceRoll.Next(1, 7) <= 2)
        {
            if (diceRoll.Next(1, 3) == 1)
                lastname = lastname.Substring(0, 2);
            else if (diceRoll.Next(1, 3) == 1)
                lastname = lastname.Substring(0, 1);
            else if (surname.Length != 0)
                lastname = lastname.Substring(0, 0);
        }
        // choose separator
        string separator = separators[diceRoll.Next(0, separators.Length - 1)];
        if (surname.Length == 0 || lastname.Length == 0)
            separator = "";

        // add a random number
        if (diceRoll.Next(1, 10) == 1)
            number = diceRoll.Next(0, 100).ToString();

        //surnameFirst? 
        if (diceRoll.Next(1, 7) < 5)
            return $"{surname}{separator}{lastname}{number}@{domain}".ToLower().Trim();

        else
            return $"{lastname}{separator}{surname}{number}@{domain}".ToLower().Trim();
    }

    private List<InternationalNames> GetInternationalNames()
    {
        return File.ReadLines(csvPathNames)
            .Select(Line =>
            {
                string[] csvColumn = Line.Split(',');
                return new InternationalNames(csvColumn[0], csvColumn[1]);
            })
            .ToList();
    }

    private List<string> GetCountryCode()
    {
        return File.ReadLines(csvPathCountryCodes)
            .Select(Line =>
            {
                string[] csvColumn = Line.Split(',');
                return csvColumn[1];
            })
            .ToList();
    }

    private List<string> GetDomains()
    {
        return File.ReadLines(csvPathDomains)
            .Select(Line =>
            {
                string[] csvColumn = Line.Split(',');
                return csvColumn[0];
            })
            .ToList();
    }
}