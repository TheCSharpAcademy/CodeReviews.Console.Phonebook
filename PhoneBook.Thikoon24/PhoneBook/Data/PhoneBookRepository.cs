using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;

namespace PhoneBook.Data;

internal class PhoneBookRepository(DbContextOptions<PhoneBookContext> options)
{
    private readonly DbContextOptions<PhoneBookContext> _options = options;

    public async Task CreateContactAsync(Contact contact)
    {
        using var db = new PhoneBookContext(_options);

        db.Add(contact);

        await db.SaveChangesAsync();
    }

    public async Task<List<Contact>> GetAllContactsAsync()
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.Include(contact => contact.Category).ToListAsync();
    }

    public async Task<Contact?> GetContactByIdAsync(int id)
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.FindAsync(id);
    }

    public async Task<bool> UpdateContactAsync(Contact updatedContact)
    {
        using var db = new PhoneBookContext(_options);

        var contact = await db.Contacts.FindAsync(updatedContact.ContactId);

        if (contact is null)
            return false;

        contact.Name = updatedContact.Name;
        contact.Email = updatedContact.Email;
        contact.PhoneNumber = updatedContact.PhoneNumber;
        contact.CategoryId = updatedContact.CategoryId;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteContactByIdAsync(int id)
    {
        using var db = new PhoneBookContext(_options);

        var contact = await db.Contacts.FindAsync(id);

        if (contact is null)
            return false;

        db.Remove(contact);

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludingContactId = null)
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.AnyAsync(contact => contact.Email == email && (!excludingContactId.HasValue || contact.ContactId != excludingContactId.Value));
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        using var db = new PhoneBookContext(_options);
        return await db.Categories.OrderBy(category => category.Name).ToListAsync();
    }

    public async Task<bool> CategoryNameExistsAsync(string name, int? excludingCategoryId = null)
    {
        using var db = new PhoneBookContext(_options);
        return await db.Categories.AnyAsync(category => category.Name == name && (!excludingCategoryId.HasValue || category.CategoryId != excludingCategoryId.Value));
    }

    public async Task CreateCategoryAsync(string name)
    {
        using var db = new PhoneBookContext(_options);
        db.Categories.Add(new Category { Name = name });
        await db.SaveChangesAsync();
    }

    public async Task<bool> RenameCategoryAsync(int id, string name)
    {
        using var db = new PhoneBookContext(_options);
        var category = await db.Categories.FindAsync(id);

        if (category is null)
            return false;

        category.Name = name;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryByIdAsync(int id)
    {
        using var db = new PhoneBookContext(_options);

        var category = await db.Categories.FindAsync(id);
        if (category is null)
            return false;

        var contacts = await db.Contacts.Where(contact => contact.CategoryId == id).ToListAsync();

        foreach (var contact in contacts)
            contact.CategoryId = 1;

        db.Categories.Remove(category);
        await db.SaveChangesAsync();

        return true;
    }
}