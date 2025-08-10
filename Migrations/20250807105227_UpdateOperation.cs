using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensesTrackerApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOperation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BalanceId",
                table: "Operations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Operations_BalanceId",
                table: "Operations",
                column: "BalanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Balances_BalanceId",
                table: "Operations",
                column: "BalanceId",
                principalTable: "Balances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Balances_BalanceId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_BalanceId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "BalanceId",
                table: "Operations");
        }
    }
}
