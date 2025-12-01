using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventarioAPI.Migrations
{
    /// <inheritdoc />
    public partial class InventarioEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Transacciones");

            migrationBuilder.AddColumn<int>(
                name: "TipoTransaccionId",
                table: "Transacciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Producto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CantidadActual",
                table: "Producto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CodigoProducto",
                table: "Producto",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Inventarios",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Existencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UltimaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_InventarioProducto_Producto",
                        column: x => x.ProductoId,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TipoTransacciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoTransacciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosInventarios",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UltimaFechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    TipoTransaccionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Producto",
                        column: x => x.ProductoId,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosInventarios_TipoTransacciones_TipoTransaccionId",
                        column: x => x.TipoTransaccionId,
                        principalTable: "TipoTransacciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TipoTransacciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Entrada" },
                    { 2, "Salida" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transacciones_TipoTransaccionId",
                table: "Transacciones",
                column: "TipoTransaccionId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventarios_ProductoId",
                table: "Inventarios",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventarios_ProductoId",
                table: "MovimientosInventarios",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventarios_TipoTransaccionId",
                table: "MovimientosInventarios",
                column: "TipoTransaccionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transacciones_TipoTransacciones_TipoTransaccionId",
                table: "Transacciones",
                column: "TipoTransaccionId",
                principalTable: "TipoTransacciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transacciones_TipoTransacciones_TipoTransaccionId",
                table: "Transacciones");

            migrationBuilder.DropTable(
                name: "Inventarios");

            migrationBuilder.DropTable(
                name: "MovimientosInventarios");

            migrationBuilder.DropTable(
                name: "TipoTransacciones");

            migrationBuilder.DropIndex(
                name: "IX_Transacciones_TipoTransaccionId",
                table: "Transacciones");

            migrationBuilder.DropColumn(
                name: "TipoTransaccionId",
                table: "Transacciones");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Producto");

            migrationBuilder.DropColumn(
                name: "CantidadActual",
                table: "Producto");

            migrationBuilder.DropColumn(
                name: "CodigoProducto",
                table: "Producto");

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "Transacciones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
