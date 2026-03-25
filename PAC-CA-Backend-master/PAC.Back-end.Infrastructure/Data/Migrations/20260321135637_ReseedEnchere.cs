using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PAC.Back_end.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReseedEnchere : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "Ventes",
                columns: new[] { "Id", "Date", "DateDebut", "Duree", "MiseMin", "OeuvreId", "Prix", "Quantity", "Status", "TypeVente", "UserId" },
                values: new object[] { 1, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(60, 0, 0, 0, 0), 100m, 3, null, 1, "AuxEncheres", "Enchere", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Ventes",
                columns: new[] { "Id", "Date", "OeuvreId", "Prix", "Quantity", "Status", "TypeVente", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1500.00m, 1, "EnAttentePaiement", "Vente", 1 },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1500.00m, 1, "Payee", "Vente", 3 }
                });

            migrationBuilder.InsertData(
                table: "Ventes",
                columns: new[] { "Id", "Date", "DateDebut", "Duree", "MiseMin", "OeuvreId", "Prix", "Quantity", "Status", "TypeVente", "UserId" },
                values: new object[] { 3, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(60, 0, 0, 0, 0), 100m, 3, null, 1, "AuxEncheres", "Enchere", 1 });
        }
    }
}
