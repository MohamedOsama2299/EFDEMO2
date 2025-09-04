using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFDEMO2.Migrations
{
    /// <inheritdoc />
    public partial class OneToOneRelationShip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MangerId",
                table: "departments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_departments_MangerId",
                table: "departments",
                column: "MangerId");

            migrationBuilder.AddForeignKey(
                name: "FK_departments_Employees_MangerId",
                table: "departments",
                column: "MangerId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_departments_Employees_MangerId",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "IX_departments_MangerId",
                table: "departments");

            migrationBuilder.DropColumn(
                name: "MangerId",
                table: "departments");
        }
    }
}
