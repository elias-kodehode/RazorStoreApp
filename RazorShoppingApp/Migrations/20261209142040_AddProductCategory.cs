using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RazorShoppingApp.Migrations;

/// <inheritdoc />
public partial class _20261209142040_AddProductCategory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "Products",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "uncategorized");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Category",
            table: "Products");
    }
}
