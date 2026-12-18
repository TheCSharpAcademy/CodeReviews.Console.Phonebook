using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261207205821_CreatePhonebookTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "phonebook");

        migrationBuilder.CreateTable(
            name: "Contacts",
            schema: "phonebook",
            columns: table => new
            {
                IdContact = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Lastname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contacts", x => x.IdContact);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Contacts",
            schema: "phonebook");
    }
}
