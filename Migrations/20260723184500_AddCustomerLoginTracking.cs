using ECommerce_Web.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce_Web.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260723184500_AddCustomerLoginTracking")]
    public partial class AddCustomerLoginTracking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginAt",
                table: "CustomerAccounts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoginCount",
                table: "CustomerAccounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastLoginAt",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "LoginCount",
                table: "CustomerAccounts");
        }
    }
}
