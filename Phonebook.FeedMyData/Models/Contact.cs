using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phonebook;

internal class Contact
{
    [Key]
    public int IdContact { get; set; }

    [ForeignKey("Category")]
    public int IdCategory { get; set; }
    public virtual Category? Category { get; set; }

    public string? Surname { get; set; }
    public string? Lastname { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    public Contact() { }

    public Contact(string surname, string lastname, string phoneNumber, string email, int idCategory = 1)
    {
        Surname = surname;
        Lastname = lastname;
        PhoneNumber = phoneNumber;
        Email = email;
        IdCategory = idCategory;
    }
}