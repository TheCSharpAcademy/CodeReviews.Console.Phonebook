using Spectre.Console;
using Phonebook.Data;
using Phonebook.UI;
using Phonebook.DTO;
using Phonebook.Extensions;

namespace Phonebook;

internal partial class UserInterface
{
    private void AddContact()
    {
        Color color = Color.Green;

        while (true)
        {
            AnsiConsole.MarkupLine($"[{color}][bold]+ New Contact +[/][/]\n");
            using var db = new PhonebookContext(_contextOptions);

            string surname = UserInput.GetSurname();
            string lastname = UserInput.GetLastName();
            string email = UserInput.GetEmail();
            string phoneNumber = UserInput.GetPhoneNumber();
            Category category = GetCategory(color, db);
            Contact newContact = new(surname, lastname, phoneNumber, email, category);

            Displayer.PrintTable(
                ContactMapper.MapToDTO(newContact),
                "New Contact",
                color);

            if (AnsiConsole.Confirm("Add the contact to the Phonebook?"))
            {
                if (!QueryCategory(db).Contains(newContact.Category))
                {
                    db.Add(newContact.Category);
                    AnsiConsole.MarkupLine($"[{color}]New category created.[/]");
                }
                db.Add(newContact);
                SaveChanges(db);
                AnsiConsole.MarkupLine($"[{color}]The contact has been added.[/]");
            }
            else
                AnsiConsole.MarkupLine($"[red]The new contact has been discarded.[/]");

            AnsiConsole.WriteLine();
            if (!AnsiConsole.Confirm($"\n[{color}]Add[/] another contact?"))
                break;

            AnsiConsole.WriteLine("-------------------------------------\n");
        }
    }

    private Category GetCategory(Color color, PhonebookContext db)
    {
        List<Category> categories = QueryCategory(db);
        Category newCategory = new("_new category");

        categories.Add(newCategory);
        categories.OrderBy(c => c.Name);
        Category selection = ChoicesPrompt.SingleSelect(categories, "Choose a category", color);

        if (selection == newCategory)
        {
            if (!AddCategoryNoLoop(color, db))
            {
                categories.Remove(newCategory);
                selection = ChoicesPrompt.SingleSelect(categories, "Choose a category", color);
                // Default category is defined in the model builder
                // selection = categories.FirstOrDefault(c => c.IdCategory == 1);
                // AnsiConsole.WriteLine("Default category 'NA' has been applied.");
                return selection;
            }
            var newestCategory = QueryCategory(db).OrderByDescending(c => c.IdCategory).FirstOrDefault();
            return newestCategory;
        }
        else
            return selection;
    }

    private void AddCategory()
    {
        Color color = Color.Green;

        using var db = new PhonebookContext(_contextOptions);
        while (true)
        {
            AddCategoryNoLoop(color, db);
            if (!AnsiConsole.Confirm($"\n[{color}]Add[/] another category?"))
                break;
            AnsiConsole.WriteLine("-------------------------------------\n");
        }
    }

    private bool AddCategoryNoLoop(Color color, PhonebookContext db)
    {
        AnsiConsole.MarkupLine($"[{color}][bold]+ New Category +[/][/]\n");

        string name = UserInput.GetCategoryName();
        while (QueryCategory(db).Any(c => c.Name.CleanUp() == name.CleanUp()))
        {
            AnsiConsole.MarkupLine($"[red]The category already exists.[/]");
            if (AnsiConsole.Confirm("Give another name?"))
                name = UserInput.GetCategoryName();
            else
            {
                Displayer.GoBackPressKey();
                return false;
            }
        }

        if (AnsiConsole.Confirm("Add it to the Phonebook?"))
        {
            db.Add(new Category(name));
            SaveChanges(db);
            AnsiConsole.MarkupLine($"[{color}]The category has been added.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]The new category has been discarded.[/]");
            return false;
        }
        return true;
    }
}