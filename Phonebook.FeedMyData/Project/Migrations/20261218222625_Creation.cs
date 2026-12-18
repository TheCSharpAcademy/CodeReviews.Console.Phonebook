using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261218222625_Creation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "phonebook");

        migrationBuilder.CreateTable(
            name: "Categories",
            schema: "phonebook",
            columns: table => new
            {
                IdCategory = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.IdCategory);
            });

        migrationBuilder.CreateTable(
            name: "Contacts",
            schema: "phonebook",
            columns: table => new
            {
                IdContact = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdCategory = table.Column<int>(type: "int", nullable: false),
                Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Lastname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contacts", x => x.IdContact);
                table.ForeignKey(
                    name: "FK_Contacts_Categories_IdCategory",
                    column: x => x.IdCategory,
                    principalSchema: "phonebook",
                    principalTable: "Categories",
                    principalColumn: "IdCategory",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            schema: "phonebook",
            table: "Categories",
            columns: new[] { "IdCategory", "Name" },
            values: new object[,]
            {
                { 1, "NA" },
                { 2, "Family" },
                { 3, "Friends" }
            });

        migrationBuilder.InsertData(
            schema: "phonebook",
            table: "Contacts",
            columns: new[] { "IdContact", "Email", "IdCategory", "Lastname", "PhoneNumber", "Surname" },
            values: new object[,]
            {
                { 1, "min-ji52@icloud.com", 3, "Kim", "+1-876 578 172 523 20", "Min-ji" },
                { 2, "elena-ferreira@tiscali.it", 3, "Ferreira", "+98 773 262 542 70", "Elena" },
                { 3, "arjun.no@outlook.com", 3, "Nowak", "+82 381 866 440 57", "Arjun" },
                { 4, "gab.garcia@hotmail.com", 2, "Garcia", "+385 773 774 366 20", "Gabriel" },
                { 5, "min-ji.taylor@att.net", 2, "Taylor", "+44 470 952 321 24", "Min-ji" },
                { 6, "i_co@optusnet.com.au", 1, "Costa", "+39 832 696 928 74", "Ingrid" },
                { 7, "emr_tran@aol.com", 3, "Tran", "+216 064 867 746 87", "Emre" },
                { 8, "isabella.kh@orange.fr", 3, "Khumalo", "+92 873 530 537 00", "Isabella" },
                { 9, "ler.hassan@hotmail.es", 2, "Hassan", "+84 785 616 882 88", "Lerato" },
                { 10, "james@126.com", 1, "Patel", "+41 886 621 441 07", "James" },
                { 11, "marek_khumalo95@mail.com", 3, "Khumalo", "+213 125 611 450 68", "Marek" },
                { 12, "ibrahim.adebayo63@bellsouth.net", 3, "Adebayo", "+46 705 200 230 36", "Ibrahim" },
                { 13, "priya.petrenko33@protonmail.ch", 2, "Petrenko", "+98 905 728 882 91", "Priya" },
                { 14, "johansson_fatima57@free.fr", 2, "Johansson", "+41 932 542 593 32", "Fatima" },
                { 15, "olivia-mensah@xtra.co.nz", 1, "Mensah", "+256 834 693 102 01", "Olivia" },
                { 16, "petrova.aino@outlook.de", 3, "Petrova", "+82 985 948 520 72", "Aino" },
                { 17, "elena@hotmail.com", 2, "Fernandez", "+994 480 307 981 64", "Elena" },
                { 18, "v_min-ji@charter.net", 2, "Virtanen", "+372 058 208 886 22", "Min-ji" },
                { 19, "muller.freja@cox.net", 1, "Muller", "+977 314 611 116 42", "Freja" },
                { 20, "aydın.noah@yahoo.com", 1, "Aydın", "+91 028 823 166 41", "Noah" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Contacts_IdCategory",
            schema: "phonebook",
            table: "Contacts",
            column: "IdCategory");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Contacts",
            schema: "phonebook");

        migrationBuilder.DropTable(
            name: "Categories",
            schema: "phonebook");
    }
}
