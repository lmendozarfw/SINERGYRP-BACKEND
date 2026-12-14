using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ClienteClasificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "clasificacion_cliente_id",
                table: "clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_clasificacion_cliente_id",
                table: "clientes",
                column: "clasificacion_cliente_id");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_clasificaciones_cliente_clasificacion_cliente_id",
                table: "clientes",
                column: "clasificacion_cliente_id",
                principalTable: "clasificaciones_cliente",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_clasificaciones_cliente_clasificacion_cliente_id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_clasificacion_cliente_id",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "clasificacion_cliente_id",
                table: "clientes");
        }
    }
}
