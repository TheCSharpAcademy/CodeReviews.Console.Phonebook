using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261216203310_Creation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "IdCategory",
            schema: "phonebook",
            table: "Contacts",
            type: "int",
            nullable: false,
            defaultValue: 0);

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

        migrationBuilder.InsertData(
            schema: "phonebook",
            table: "Categories",
            columns: new[] { "IdCategory", "Name" },
            values: new object[,]
            {
                { 1, "Familly" },
                { 2, "Work" },
                { 3, "Friends" }
            });

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 1,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 2,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 3,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 4,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 5,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 6,
            column: "IdCategory",
            value: 1);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 7,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 8,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 9,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 10,
            column: "IdCategory",
            value: 1);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 11,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 12,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 13,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 14,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 15,
            column: "IdCategory",
            value: 1);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 16,
            column: "IdCategory",
            value: 3);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 17,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 18,
            column: "IdCategory",
            value: 2);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 19,
            column: "IdCategory",
            value: 1);

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Contacts",
            keyColumn: "IdContact",
            keyValue: 20,
            column: "IdCategory",
            value: 1);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Categories",
            schema: "phonebook");

        migrationBuilder.DropColumn(
            name: "IdCategory",
            schema: "phonebook",
            table: "Contacts");
    }
}
