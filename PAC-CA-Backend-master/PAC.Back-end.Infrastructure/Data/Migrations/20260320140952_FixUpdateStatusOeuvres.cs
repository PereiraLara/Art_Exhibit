using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAC.Back_end.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixUpdateStatusOeuvres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Oeuvres",
                keyColumn: "Id",
                keyValue: 3,
                column: "Stock",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Date", "DateDebut", "Duree", "OeuvreId" },
                values: new object[] { new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(13, 0, 0, 0, 0), 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Oeuvres",
                keyColumn: "Id",
                keyValue: 3,
                column: "Stock",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Date", "DateDebut", "Duree", "OeuvreId" },
                values: new object[] { new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 8, 0, 0), 1 });
        }
    }
}
