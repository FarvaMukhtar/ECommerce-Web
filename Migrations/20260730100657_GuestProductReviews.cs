using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce_Web.Migrations
{
    /// <inheritdoc />
    public partial class GuestProductReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductReviews_CustomerAccounts_CustomerAccountId",
                table: "ProductReviews");

            migrationBuilder.DropIndex(
                name: "IX_ProductReviews_ProductId_CustomerAccountId",
                table: "ProductReviews");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerAccountId",
                table: "ProductReviews",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ProductReviews",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReviewerName",
                table: "ProductReviews",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ProductReviews",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_ProductId",
                table: "ProductReviews",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductReviews_CustomerAccounts_CustomerAccountId",
                table: "ProductReviews",
                column: "CustomerAccountId",
                principalTable: "CustomerAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductReviews_CustomerAccounts_CustomerAccountId",
                table: "ProductReviews");

            migrationBuilder.DropIndex(
                name: "IX_ProductReviews_ProductId",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "ReviewerName",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ProductReviews");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerAccountId",
                table: "ProductReviews",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductReviews_ProductId_CustomerAccountId",
                table: "ProductReviews",
                columns: new[] { "ProductId", "CustomerAccountId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductReviews_CustomerAccounts_CustomerAccountId",
                table: "ProductReviews",
                column: "CustomerAccountId",
                principalTable: "CustomerAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
