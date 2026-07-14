using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VerifyChain.Migrations
{
    /// <inheritdoc />
    public partial class addedCIDFORIPFS1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoCID",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoCID",
                table: "Users");
        }
    }
}
