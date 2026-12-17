using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phonebook.FeedMyData.Migrations;

/// <inheritdoc />
public partial class _20261216215414_Log2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Contacts_IdCategory",
            schema: "phonebook",
            table: "Contacts",
            column: "IdCategory");

        migrationBuilder.AddForeignKey(
            name: "FK_Contacts_Categories_IdCategory",
            schema: "phonebook",
            table: "Contacts",
            column: "IdCategory",
            principalSchema: "phonebook",
            principalTable: "Categories",
            principalColumn: "IdCategory",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Contacts_Categories_IdCategory",
            schema: "phonebook",
            table: "Contacts");

        migrationBuilder.DropIndex(
            name: "IX_Contacts_IdCategory",
            schema: "phonebook",
            table: "Contacts");
    }
}
