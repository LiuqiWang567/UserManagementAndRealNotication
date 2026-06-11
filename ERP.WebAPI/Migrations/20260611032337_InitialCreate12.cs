using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$3Qp6Xh9cFzNwP2L7sR4tK.uM5vW1xY2zA3B4C5D6E7F8G9H0I1J2K" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 6, 11, 11, 18, 20, 978, DateTimeKind.Local).AddTicks(2704), "$2a$11$e5pUS4hwRMGmg1b9kofRFesttlxw2OHSt.JrxpxfQcCm20Vs6d7QO" });
        }
    }
}
