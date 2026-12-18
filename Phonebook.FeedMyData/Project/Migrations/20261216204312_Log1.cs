using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261216204312_Log1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Categories",
            keyColumn: "IdCategory",
            keyValue: 1,
            column: "Name",
            value: "NA");

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Categories",
            keyColumn: "IdCategory",
            keyValue: 2,
            column: "Name",
            value: "Family");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Categories",
            keyColumn: "IdCategory",
            keyValue: 1,
            column: "Name",
            value: "Familly");

        migrationBuilder.UpdateData(
            schema: "phonebook",
            table: "Categories",
            keyColumn: "IdCategory",
            keyValue: 2,
            column: "Name",
            value: "Work");
    }
}
