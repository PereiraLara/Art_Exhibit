using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAC.Back_end.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class VenteBasedStatusFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Date", "DateDebut", "Duree" },
                values: new object[] { new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(60, 0, 0, 0, 0) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Ventes",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Date", "DateDebut", "Duree" },
                values: new object[] { new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(13, 0, 0, 0, 0) });
        }
    }
}
