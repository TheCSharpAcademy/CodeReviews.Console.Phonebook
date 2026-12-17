namespace Phonebook.Services;

internal static class ContactSearch
{
    public static List<Contact> Keyword(List<Contact> contacts, string input)
    {
        string keyword = input.ToLower().Replace(" ", "");

        contacts.OrderBy(c => c.IdContact);
        List<Contact> result = new();

        foreach (Contact c in contacts)
        {
            if (c.Category.Name.Replace(" ", "").Contains(keyword, StringComparison.OrdinalIgnoreCase))
                result.Add(c);
            else if (c.Lastname.Replace(" ", "").Contains(keyword, StringComparison.OrdinalIgnoreCase))
                result.Add(c);
            else if (c.Surname.Replace(" ", "").Contains(keyword, StringComparison.OrdinalIgnoreCase))
                result.Add(c);
            else if (c.Email.Replace(" ", "").Contains(keyword, StringComparison.OrdinalIgnoreCase))
                result.Add(c);
            else if (c.PhoneNumber.Replace(" ", "").Contains(keyword, StringComparison.OrdinalIgnoreCase))
                result.Add(c);
        }
        return result;
    }
}