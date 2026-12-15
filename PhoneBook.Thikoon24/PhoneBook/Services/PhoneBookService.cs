using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Services;

internal class PhoneBookService(PhoneBookRepository phoneBookRepository)
{
    private readonly PhoneBookRepository _phoneBookRepository = phoneBookRepository;

    public async Task<(bool success, string errorMessage)> CreateContactAsync(string name, string email, string phoneNumber, int? categoryId = null)
    {
        if (!await IsEmailAvailableAsync(email))
        {
            return (false, "That email already exists.");
        }

        var contact = new Contact
        {
            Name = name,
            Email = email,
            PhoneNumber = phoneNumber,
            CategoryId = categoryId ?? 1
        };

        await _phoneBookRepository.CreateContactAsync(contact);
        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> UpdateContactAsync(Contact contact)
    {
        if (!await IsEmailAvailableAsync(contact.Email, contact.ContactId))
        {
            return (false, "That email already exists.");
        }

        if (!await _phoneBookRepository.UpdateContactAsync(contact))
        {
            return (false, "An unexpected error happened, please try again.");
        }

        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> DeleteContactByIdAsync(int id)
    {
        if (!await _phoneBookRepository.DeleteContactByIdAsync(id))
        {
            return (false, "An unexpected error happened, please try again.");
        }

        return (true, "");
    }

    public async Task<bool> IsEmailAvailableAsync(string email, int? excludingContactId = null) => !await _phoneBookRepository.EmailExistsAsync(email, excludingContactId);
    public async Task<Contact?> GetContactByIdAsync(int id) => await _phoneBookRepository.GetContactByIdAsync(id);
    public async Task<List<Contact>> GetAllContactsAsync() => await _phoneBookRepository.GetAllContactsAsync();
    public async Task<List<Category>> GetAllCategoriesAsync() => await _phoneBookRepository.GetAllCategoriesAsync();

    public async Task<(bool success, string errorMessage)> CreateCategoryAsync(string name)
    {
        name = name.Trim();

        if (name.Length == 0)
            return (false, "Category name cannot be empty.");

        if (await _phoneBookRepository.CategoryNameExistsAsync(name))
            return (false, "A category with that name already exists.");

        await _phoneBookRepository.CreateCategoryAsync(name);
        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> RenameCategoryAsync(int id, string name)
    {
        name = name.Trim();

        if (name.Length == 0)
            return (false, "Category name cannot be empty.");

        if (await _phoneBookRepository.CategoryNameExistsAsync(name, id))
            return (false, "A category with that name already exists.");

        if (!await _phoneBookRepository.RenameCategoryAsync(id, name))
            return (false, "Category not found.");

        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> DeleteCategoryByIdAsync(int id)
    {
        if (!await _phoneBookRepository.DeleteCategoryByIdAsync(id))
            return (false, "An unexpected error happened, please try again.");

        return (true, "");
    }
}
