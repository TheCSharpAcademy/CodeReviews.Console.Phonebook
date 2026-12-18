namespace Phonebook;

internal class Category
{
    public int IdCategory { get; set; }
    public string? Name { get; set; }

    public virtual List<Contact> Contacts { get; set; } = new List<Contact>();

    public Category() { }

    public Category(string name)
    {
        Name = name;
    }
}