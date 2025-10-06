using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchantLoginFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "CreatedAt", "IsSuperAdmin", "Password", "Username" },
                values: new object[] { 1, new DateTime(2025, 10, 1, 22, 18, 22, 926, DateTimeKind.Utc).AddTicks(4035), true, "$2a$11$rfzr.nhFP3BHkuVFnqNYp.mrbyu5DCqt.BZ9fZdcd1eFEqPmwuHSa", "admin" });
        }
    }
}
