using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RazorShoppingApp.Migrations;

/// <inheritdoc />
public partial class _20261214042024_RemovePaymentMethodFromOrder : Migration
{
	/// <inheritdoc />
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropColumn(
			name: "PaymentMethod",
			table: "Orders");
	}

	/// <inheritdoc />
	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<string>(
			name: "PaymentMethod",
			table: "Orders",
			type: "nvarchar(32)",
			maxLength: 32,
			nullable: false,
			defaultValue: "Credit");
	}
}
