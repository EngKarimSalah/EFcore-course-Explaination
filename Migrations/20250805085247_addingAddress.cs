using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Software_Layered_Archituctre_example.Migrations
{
    /// <inheritdoc />
    public partial class addingAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "BankAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "address",
                table: "BankAccounts");
        }
    }
}
