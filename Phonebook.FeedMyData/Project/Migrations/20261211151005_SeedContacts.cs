using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261211151005_SeedContacts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "phonebook",
            table: "Contacts",
            columns: new[] { "IdContact", "Email", "Lastname", "PhoneNumber", "Surname" },
            values: new object[,]
            {
                { 1, "min-ji52@icloud.com", "Kim", "+1-876 578 172 523 20", "Min-ji" },
                { 2, "elena-ferreira@tiscali.it", "Ferreira", "+98 773 262 542 70", "Elena" },
                { 3, "arjun.no@outlook.com", "Nowak", "+82 381 866 440 57", "Arjun" },
                { 4, "gab.garcia@hotmail.com", "Garcia", "+385 773 774 366 20", "Gabriel" },
                { 5, "min-ji.taylor@att.net", "Taylor", "+44 470 952 321 24", "Min-ji" },
                { 6, "i_co@optusnet.com.au", "Costa", "+39 832 696 928 74", "Ingrid" },
                { 7, "emr_tran@aol.com", "Tran", "+216 064 867 746 87", "Emre" },
                { 8, "isabella.kh@orange.fr", "Khumalo", "+92 873 530 537 00", "Isabella" },
                { 9, "ler.hassan@hotmail.es", "Hassan", "+84 785 616 882 88", "Lerato" },
                { 10, "james@126.com", "Patel", "+41 886 621 441 07", "James" },
                { 11, "marek_khumalo95@mail.com", "Khumalo", "+213 125 611 450 68", "Marek" },
                { 12, "ibrahim.adebayo63@bellsouth.net", "Adebayo", "+46 705 200 230 36", "Ibrahim" },
                { 13, "priya.petrenko33@protonmail.ch", "Petrenko", "+98 905 728 882 91", "Priya" },
                { 14, "johansson_fatima57@free.fr", "Johansson", "+41 932 542 593 32", "Fatima" },
                { 15, "olivia-mensah@xtra.co.nz", "Mensah", "+256 834 693 102 01", "Olivia" },
                { 16, "petrova.aino@outlook.de", "Petrova", "+82 985 948 520 72", "Aino" },
                { 17, "elena@hotmail.com", "Fernandez", "+994 480 307 981 64", "Elena" },
                { 18, "v_min-ji@charter.net", "Virtanen", "+372 058 208 886 22", "Min-ji" },
                { 19, "muller.freja@cox.net", "Muller", "+977 314 611 116 42", "Freja" },
                { 20, "aydın.noah@yahoo.com", "Aydın", "+91 028 823 166 41", "Noah" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 1);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 2);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 3);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 4);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 5);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 6);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 7);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 8);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 9);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 10);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 11);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 12);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 13);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 14);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 15);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 16);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 17);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 18);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 19);

        migrationBuilder.DeleteData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 20);
    }
}
