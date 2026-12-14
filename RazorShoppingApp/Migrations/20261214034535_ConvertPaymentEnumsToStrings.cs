using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RazorShoppingApp.Migrations;

/// <inheritdoc />
public partial class _20261214034535_ConvertPaymentEnumsToStrings : Migration
{
	/// <inheritdoc />
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AlterColumn<string>(
			name: "PaymentStatus",
			table: "Orders",
			type: "nvarchar(32)",
			maxLength: 32,
			nullable: false,
			oldClrType: typeof(int),
			oldType: "int");

		migrationBuilder.AlterColumn<string>(
			name: "PaymentMethod",
			table: "Orders",
			type: "nvarchar(32)",
			maxLength: 32,
			nullable: false,
			oldClrType: typeof(int),
			oldType: "int");

		migrationBuilder.Sql("""
            UPDATE Orders
            SET PaymentMethod = CASE PaymentMethod
                WHEN '0' THEN 'Credit'
                WHEN '1' THEN 'Vipps'
                ELSE PaymentMethod
            END;

            UPDATE Orders
            SET PaymentStatus = CASE PaymentStatus
                WHEN '0' THEN 'Incomplete'
                WHEN '1' THEN 'Pending'
                WHEN '2' THEN 'Failed'
                WHEN '3' THEN 'Cancelled'
                WHEN '4' THEN 'Refunded'
                WHEN '5' THEN 'Completed'
                ELSE PaymentStatus
            END;
            """);
	}

	/// <inheritdoc />
	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.Sql("""
            UPDATE Orders
            SET PaymentMethod = CASE PaymentMethod
                WHEN 'Credit' THEN '0'
                WHEN 'Vipps' THEN '1'
                ELSE PaymentMethod
            END;

            UPDATE Orders
            SET PaymentStatus = CASE PaymentStatus
                WHEN 'Incomplete' THEN '0'
                WHEN 'Pending' THEN '1'
                WHEN 'Failed' THEN '2'
                WHEN 'Cancelled' THEN '3'
                WHEN 'Refunded' THEN '4'
                WHEN 'Completed' THEN '5'
                ELSE PaymentStatus
            END;
            """);

		migrationBuilder.AlterColumn<int>(
			name: "PaymentStatus",
			table: "Orders",
			type: "int",
			nullable: false,
			oldClrType: typeof(string),
			oldType: "nvarchar(32)",
			oldMaxLength: 32);

		migrationBuilder.AlterColumn<int>(
			name: "PaymentMethod",
			table: "Orders",
			type: "int",
			nullable: false,
			oldClrType: typeof(string),
			oldType: "nvarchar(32)",
			oldMaxLength: 32);
	}
}