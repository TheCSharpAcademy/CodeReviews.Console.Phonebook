namespace Phonebook.DTO;

internal static class ContactMapper
{
    public static ContactDTO MapToDTO(Contact contact)
    {
        return new ContactDTO
        (
            contact.Surname,
            contact.Lastname,
            contact.PhoneNumber,
            contact.Email,
            contact.Category.Name
        );
    }

    public static List<ContactDTO> MapToDTO(List<Contact> contacts)
    {
        List<ContactDTO> contactDTOs = new();

        foreach (Contact contact in contacts)
            contactDTOs.Add(
            new ContactDTO
            (
                contact.Surname,
                contact.Lastname,
                contact.PhoneNumber,
                contact.Email,
                contact.Category.Name
            ));

        return contactDTOs;
    }
}