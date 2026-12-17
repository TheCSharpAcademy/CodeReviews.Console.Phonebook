using Microsoft.EntityFrameworkCore;

namespace Phonebook.Extensions;

internal static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    IdCategory = 1,
                    Name = "NA"
                },
                new Category
                {
                    IdCategory = 2,
                    Name = "Family"
                },
                new Category
                {
                    IdCategory = 3,
                    Name = "Friends"
                });


        modelBuilder.Entity<Contact>().HasData(
                new Contact
                {
                    IdContact = 1,
                    Surname = "Min-ji",
                    Lastname = "Kim",
                    PhoneNumber = "+1-876 578 172 523 20",
                    Email = "min-ji52@icloud.com",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 2,
                    Surname = "Elena",
                    Lastname = "Ferreira",
                    PhoneNumber = "+98 773 262 542 70",
                    Email = "elena-ferreira@tiscali.it",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 3,
                    Surname = "Arjun",
                    Lastname = "Nowak",
                    PhoneNumber = "+82 381 866 440 57",
                    Email = "arjun.no@outlook.com",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 4,
                    Surname = "Gabriel",
                    Lastname = "Garcia",
                    PhoneNumber = "+385 773 774 366 20",
                    Email = "gab.garcia@hotmail.com",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 5,
                    Surname = "Min-ji",
                    Lastname = "Taylor",
                    PhoneNumber = "+44 470 952 321 24",
                    Email = "min-ji.taylor@att.net",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 6,
                    Surname = "Ingrid",
                    Lastname = "Costa",
                    PhoneNumber = "+39 832 696 928 74",
                    Email = "i_co@optusnet.com.au",
                    IdCategory = 1,
                },
                new Contact
                {
                    IdContact = 7,
                    Surname = "Emre",
                    Lastname = "Tran",
                    PhoneNumber = "+216 064 867 746 87",
                    Email = "emr_tran@aol.com",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 8,
                    Surname = "Isabella",
                    Lastname = "Khumalo",
                    PhoneNumber = "+92 873 530 537 00",
                    Email = "isabella.kh@orange.fr",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 9,
                    Surname = "Lerato",
                    Lastname = "Hassan",
                    PhoneNumber = "+84 785 616 882 88",
                    Email = "ler.hassan@hotmail.es",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 10,
                    Surname = "James",
                    Lastname = "Patel",
                    PhoneNumber = "+41 886 621 441 07",
                    Email = "james@126.com",
                    IdCategory = 1
                },
                new Contact
                {
                    IdContact = 11,
                    Surname = "Marek",
                    Lastname = "Khumalo",
                    PhoneNumber = "+213 125 611 450 68",
                    Email = "marek_khumalo95@mail.com",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 12,
                    Surname = "Ibrahim",
                    Lastname = "Adebayo",
                    PhoneNumber = "+46 705 200 230 36",
                    Email = "ibrahim.adebayo63@bellsouth.net",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 13,
                    Surname = "Priya",
                    Lastname = "Petrenko",
                    PhoneNumber = "+98 905 728 882 91",
                    Email = "priya.petrenko33@protonmail.ch",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 14,
                    Surname = "Fatima",
                    Lastname = "Johansson",
                    PhoneNumber = "+41 932 542 593 32",
                    Email = "johansson_fatima57@free.fr",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 15,
                    Surname = "Olivia",
                    Lastname = "Mensah",
                    PhoneNumber = "+256 834 693 102 01",
                    Email = "olivia-mensah@xtra.co.nz",
                    IdCategory = 1
                },
                new Contact
                {
                    IdContact = 16,
                    Surname = "Aino",
                    Lastname = "Petrova",
                    PhoneNumber = "+82 985 948 520 72",
                    Email = "petrova.aino@outlook.de",
                    IdCategory = 3
                },
                new Contact
                {
                    IdContact = 17,
                    Surname = "Elena",
                    Lastname = "Fernandez",
                    PhoneNumber = "+994 480 307 981 64",
                    Email = "elena@hotmail.com",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 18,
                    Surname = "Min-ji",
                    Lastname = "Virtanen",
                    PhoneNumber = "+372 058 208 886 22",
                    Email = "v_min-ji@charter.net",
                    IdCategory = 2
                },
                new Contact
                {
                    IdContact = 19,
                    Surname = "Freja",
                    Lastname = "Muller",
                    PhoneNumber = "+977 314 611 116 42",
                    Email = "muller.freja@cox.net",
                    IdCategory = 1
                },
                new Contact
                {
                    IdContact = 20,
                    Surname = "Noah",
                    Lastname = "Aydın",
                    PhoneNumber = "+91 028 823 166 41",
                    Email = "aydın.noah@yahoo.com",
                    IdCategory = 1
                });
    }
}
