using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAC.Back_end.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class VenteHasPrix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrixReserve",
                table: "Ventes");

            migrationBuilder.AddColumn<decimal>(
                name: "Prix",
                table: "Ventes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Prix",
                value: 1500.00m);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Prix",
                value: 1500.00m);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                column: "Prix",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prix",
                table: "Ventes");

            migrationBuilder.AddColumn<decimal>(
                name: "PrixReserve",
                table: "Ventes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                column: "PrixReserve",
                value: null);
        }
    }
}
