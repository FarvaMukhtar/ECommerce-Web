using ECommerce_Web.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce_Web.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260728181500_UpdateOrderStatusWorkflow")]
    public partial class UpdateOrderStatusWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Old values:
            // 0 Pending, 1 Paid, 2 Processing, 3 Shipped, 4 Completed, 5 Cancelled
            // New values:
            // 0 Confirmed, 1 Shipped, 2 Completed, 3 Cancelled
            migrationBuilder.Sql(
                """
                UPDATE Orders
                SET Status = CASE Status
                    WHEN 0 THEN 0
                    WHEN 1 THEN 0
                    WHEN 2 THEN 0
                    WHEN 3 THEN 1
                    WHEN 4 THEN 2
                    WHEN 5 THEN 3
                    ELSE 0
                END;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Confirmed cannot be split back into the old Pending/Paid/Processing
            // states, so it maps back to Pending.
            migrationBuilder.Sql(
                """
                UPDATE Orders
                SET Status = CASE Status
                    WHEN 0 THEN 0
                    WHEN 1 THEN 3
                    WHEN 2 THEN 4
                    WHEN 3 THEN 5
                    ELSE 0
                END;
                """);
        }
    }
}
