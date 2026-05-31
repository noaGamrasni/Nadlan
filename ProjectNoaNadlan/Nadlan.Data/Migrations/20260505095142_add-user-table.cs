using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nadlan.Data.Migrations
{
    /// <inheritdoc />
    public partial class addusertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "userId",
                table: "Properties",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "userId",
                table: "Brokers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Properties_userId",
                table: "Properties",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_Brokers_userId",
                table: "Brokers",
                column: "userId");

            migrationBuilder.AddForeignKey(
                name: "FK_Brokers_Users_userId",
                table: "Brokers",
                column: "userId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_Users_userId",
                table: "Properties",
                column: "userId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Brokers_Users_userId",
                table: "Brokers");

            migrationBuilder.DropForeignKey(
                name: "FK_Properties_Users_userId",
                table: "Properties");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Properties_userId",
                table: "Properties");

            migrationBuilder.DropIndex(
                name: "IX_Brokers_userId",
                table: "Brokers");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "Brokers");
        }
    }
}
