using Microsoft.EntityFrameworkCore;
using Phonebook.Seeding;

namespace Phonebook.Extensions;

internal static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        var contacts = Seeder.Seed(20)
            .Select((contact, index) => new Contact
            {
                IdContact = index + 1,
                Surname = contact.Surname,
                Lastname = contact.Lastname,
                PhoneNumber = contact.PhoneNumber,
                Email = contact.Email
            });

        modelBuilder.Entity<Contact>().HasData(contacts);
    }
}
