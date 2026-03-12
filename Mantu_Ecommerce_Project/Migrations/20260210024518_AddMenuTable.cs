using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mantu_Ecommerce_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_empHabbits_Habbits_habbitsid",
                table: "empHabbits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Habbits",
                table: "Habbits");

            migrationBuilder.RenameTable(
                name: "Habbits",
                newName: "habbits");

            migrationBuilder.AddPrimaryKey(
                name: "PK_habbits",
                table: "habbits",
                column: "id");

            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ShowInHeader = table.Column<bool>(type: "bit", nullable: false),
                    ShowInFooter = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_empHabbits_habbits_habbitsid",
                table: "empHabbits",
                column: "habbitsid",
                principalTable: "habbits",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_empHabbits_habbits_habbitsid",
                table: "empHabbits");

            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.DropPrimaryKey(
                name: "PK_habbits",
                table: "habbits");

            migrationBuilder.RenameTable(
                name: "habbits",
                newName: "Habbits");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Habbits",
                table: "Habbits",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_empHabbits_Habbits_habbitsid",
                table: "empHabbits",
                column: "habbitsid",
                principalTable: "Habbits",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
