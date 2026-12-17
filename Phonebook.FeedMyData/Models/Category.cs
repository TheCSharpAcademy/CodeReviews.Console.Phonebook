using System.ComponentModel.DataAnnotations;

namespace Phonebook;

internal class Category
{
    [Key]
    public int IdCategory { get; set; }
    public string? Name { get; set; }

    public virtual List<Contact> Contacts { get; set; } = new List<Contact>();

    public Category() { }

    public Category(string name)
    {
        Name = name;
    }
}