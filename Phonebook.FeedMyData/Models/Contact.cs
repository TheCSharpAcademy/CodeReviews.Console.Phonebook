namespace Phonebook;

internal class Contact
{
    internal string? Surname { get; set; }
    internal string? Lastname { get; set; }
    internal string? PhoneNumber { get; set; }
    internal string? Email { get; set; }

    public Contact(string surname, string lastname, string phoneNumber, string email)
    {
        Surname = surname;
        Lastname = lastname;
        PhoneNumber = phoneNumber;
        Email = email;
    }
}