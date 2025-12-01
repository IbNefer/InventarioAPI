using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioAPI.Migrations
{
    /// <inheritdoc />
    public partial class InventarioEntities1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Inventarios",
                newName: "Inventario");

            migrationBuilder.RenameIndex(
                name: "IX_Inventarios_ProductoId",
                table: "Inventario",
                newName: "IX_Inventario_ProductoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Inventario",
                newName: "Inventarios");

            migrationBuilder.RenameIndex(
                name: "IX_Inventario_ProductoId",
                table: "Inventarios",
                newName: "IX_Inventarios_ProductoId");
        }
    }
}
