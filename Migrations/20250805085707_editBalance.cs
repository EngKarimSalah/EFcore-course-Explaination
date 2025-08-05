using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Software_Layered_Archituctre_example.Migrations
{
    /// <inheritdoc />
    public partial class editBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Balance",
                table: "BankAccounts",
                newName: "BalanceAmount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BalanceAmount",
                table: "BankAccounts",
                newName: "Balance");
        }
    }
}
