using Phonebook.DTO;

namespace Phonebook.Seeding;

internal static class Seeder
{
    private static string csvPathNames = Path.Combine(
                                    AppContext.BaseDirectory,
                                    @"Seeding\Source\InternationalNames.csv");
    private static string csvPathCountryCodes = Path.Combine(
                                AppContext.BaseDirectory,
                                @"Seeding\Source\CountryCode.csv");
    private static string csvPathDomains = Path.Combine(
                            AppContext.BaseDirectory,
                            @"Seeding\Source\CommonDomains.csv");

    private record InternationalNames(string SurName, string LastName);

    public static List<ContactDTO> Seed(int seedingSize = 20)
    {
        Random rand = new();
        List<InternationalNames> names = GetInternationalNames();
        List<string> countryCode = GetCountryCode();
        List<string> domains = GetDomains();
        List<ContactDTO> contactsDTO = new();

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

            contactsDTO.Add(new ContactDTO(surname, lastname, phoneNumber, email));
        }
        return contactsDTO;
    }

    private static string GenerateEmail(string surname, string lastname, List<string> domains)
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

    private static List<InternationalNames> GetInternationalNames()
    {
        return File.ReadLines(csvPathNames)
            .Select(Line =>
            {
                string[] csvColumn = Line.Split(',');
                return new InternationalNames(csvColumn[0], csvColumn[1]);
            })
            .ToList();
    }

    private static List<string> GetCountryCode()
    {
        return File.ReadLines(csvPathCountryCodes)
            .Select(Line =>
            {
                string[] csvColumn = Line.Split(',');
                return csvColumn[1];
            })
            .ToList();
    }

    private static List<string> GetDomains()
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