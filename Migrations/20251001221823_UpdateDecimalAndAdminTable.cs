using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDecimalAndAdminTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2025, 10, 1, 22, 18, 22, 926, DateTimeKind.Utc).AddTicks(4035), "$2a$11$rfzr.nhFP3BHkuVFnqNYp.mrbyu5DCqt.BZ9fZdcd1eFEqPmwuHSa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2025, 10, 1, 22, 13, 3, 205, DateTimeKind.Utc).AddTicks(5584), "$2a$11$jzv.rFQFzcuSQhFz.u6OPOEQLWP0CxZbg.ndUu09NkSNawF6Zi/Di" });
        }
    }
}
