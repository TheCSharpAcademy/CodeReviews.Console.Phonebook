using System.ComponentModel.DataAnnotations;

namespace Phonebook;

internal class Contact
{
    [Key]
    public int IdContact { get; set; }
    public string? Surname { get; set; }
    public string? Lastname { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    public Contact() { }

    public Contact(string surname, string lastname, string phoneNumber, string email)
    {
        Surname = surname;
        Lastname = lastname;
        PhoneNumber = phoneNumber;
        Email = email;
    }
}