using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Phonebook.Data;

namespace Phonebook;

internal partial class UserInterface
{
    private void SaveChanges(PhonebookContext db)
    {
        while (true)
            try
            {
                db.SaveChanges();
                return;
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not save the changes. An error came from the database."))
                    return;
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }

    private List<Contact> QueryContacts(PhonebookContext db)
    {
        while (true)
            try
            {
                return db.Contacts.ToList();
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not respond to the demand. An error came from the database."))
                    return new List<Contact>();
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }

    private Contact QueryOneContact(PhonebookContext db)
    {
        while (true)
            try
            {
                return db.Contacts.FirstOrDefault();
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not respond to the demand. An error came from the database."))
                    return new Contact();
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }

    private Category QueryOneCategory(PhonebookContext db)
    {
        while (true)
            try
            {
                return db.Categories.FirstOrDefault();
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not respond to the demand. An error came from the database."))
                    return new Category();
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }

    private List<Category> QueryCategory(PhonebookContext db)
    {
        while (true)
            try
            {
                return db.Categories.ToList();
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not respond to the demand. An error came from the database."))
                    return new List<Category>();
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }

    private List<Category> QueryCategoryWithoutDefault(PhonebookContext db)
    {
        while (true)
            try
            {
                var categories = db.Categories.ToList();
                var defaultCategory = categories.FirstOrDefault(c => c.IdCategory == 1);
                categories.Remove(defaultCategory);
                return categories;
            }
            catch (DbUpdateException)
            {
                if (!RetryDBUpdateError("We could not respond to the demand. An error came from the database."))
                    return new List<Category>();
            }
            catch (SqlException)
            {
                if (!RetryDBUpdateError("Connection lost to the database."))
                    throw;
            }
    }
}