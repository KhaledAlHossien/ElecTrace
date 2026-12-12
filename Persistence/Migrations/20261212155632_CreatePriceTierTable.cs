using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreatePriceTierTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PriceTierId",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PriceTiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTiers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_PriceTierId",
                table: "Departments",
                column: "PriceTierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_PriceTiers_PriceTierId",
                table: "Departments",
                column: "PriceTierId",
                principalTable: "PriceTiers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_PriceTiers_PriceTierId",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "PriceTiers");

            migrationBuilder.DropIndex(
                name: "IX_Departments_PriceTierId",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "PriceTierId",
                table: "Departments");
        }
    }
}
