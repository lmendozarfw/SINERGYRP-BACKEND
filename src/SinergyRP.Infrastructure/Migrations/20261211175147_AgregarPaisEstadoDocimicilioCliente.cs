using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPaisEstadoDocimicilioCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "localidad",
                table: "domicilios_cliente");

            migrationBuilder.RenameColumn(
                name: "id_municipio",
                table: "domicilios_cliente",
                newName: "municipio_id");

            migrationBuilder.RenameColumn(
                name: "id_cliente",
                table: "domicilios_cliente",
                newName: "cliente_id");

            migrationBuilder.AddColumn<int>(
                name: "estado_id",
                table: "domicilios_cliente",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "pais_id",
                table: "domicilios_cliente",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_cliente_estado_id",
                table: "domicilios_cliente",
                column: "estado_id");

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_cliente_pais_id",
                table: "domicilios_cliente",
                column: "pais_id");

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_cliente_estados_estado_id",
                table: "domicilios_cliente",
                column: "estado_id",
                principalTable: "estados",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_cliente_paises_pais_id",
                table: "domicilios_cliente",
                column: "pais_id",
                principalTable: "paises",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_cliente_estados_estado_id",
                table: "domicilios_cliente");

            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_cliente_paises_pais_id",
                table: "domicilios_cliente");

            migrationBuilder.DropIndex(
                name: "ix_domicilios_cliente_estado_id",
                table: "domicilios_cliente");

            migrationBuilder.DropIndex(
                name: "ix_domicilios_cliente_pais_id",
                table: "domicilios_cliente");

            migrationBuilder.DropColumn(
                name: "estado_id",
                table: "domicilios_cliente");

            migrationBuilder.DropColumn(
                name: "pais_id",
                table: "domicilios_cliente");

            migrationBuilder.RenameColumn(
                name: "municipio_id",
                table: "domicilios_cliente",
                newName: "id_municipio");

            migrationBuilder.RenameColumn(
                name: "cliente_id",
                table: "domicilios_cliente",
                newName: "id_cliente");

            migrationBuilder.AddColumn<string>(
                name: "localidad",
                table: "domicilios_cliente",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
