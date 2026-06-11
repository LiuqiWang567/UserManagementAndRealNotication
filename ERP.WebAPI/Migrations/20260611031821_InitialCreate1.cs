using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 6, 11, 11, 18, 20, 978, DateTimeKind.Local).AddTicks(2704), "$2a$11$e5pUS4hwRMGmg1b9kofRFesttlxw2OHSt.JrxpxfQcCm20Vs6d7QO" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 6, 11, 11, 15, 59, 963, DateTimeKind.Local).AddTicks(5908), "$2a$11$B66Yx0YNmGyNi.GJsiiDe.YeXFVR3MTmiyQ7MK2D/IGtwlDHoFnI2" });
        }
    }
}
