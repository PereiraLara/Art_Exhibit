using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAC.Back_end.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class VenteBasedStatusTrueFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.InsertData(
                table: "Ventes",
                columns: new[] { "Id", "Date", "DateDebut", "Duree", "MiseMin", "OeuvreId", "Prix", "Quantity", "Status", "TypeVente", "UserId" },
                values: new object[] { 3, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(60, 0, 0, 0, 0), 100m, 3, null, 1, "AuxEncheres", "Enchere", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "Ventes",
                columns: new[] { "Id", "Date", "DateDebut", "Duree", "MiseMin", "OeuvreId", "Prix", "Quantity", "Status", "TypeVente", "UserId" },
                values: new object[] { 15, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(60, 0, 0, 0, 0), 100m, 3, null, 1, "AuxEncheres", "Enchere", 1 });
        }
    }
}
