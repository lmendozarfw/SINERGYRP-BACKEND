using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarNamespaceUnidadNegocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_unidades_negocio_unidad_negocio_unidad_negocio_id",
                table: "clientes_unidades_negocio");

            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_cliente_municipio_municipio_id",
                table: "domicilios_cliente");

            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_proveedor_municipio_municipio_id",
                table: "domicilios_proveedor");

            migrationBuilder.DropForeignKey(
                name: "fk_emisores_fiscales_unidad_negocio_id_unidad_negocio",
                table: "emisores_fiscales");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_unidades_negocio_unidad_negocio_unidad_negocio_",
                table: "proveedores_unidades_negocio");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_unidades_negocio_unidades_negocio_unidad_negocio_id",
                table: "clientes_unidades_negocio",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_cliente_municipios_municipio_id",
                table: "domicilios_cliente",
                column: "id_municipio",
                principalTable: "municipios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_proveedor_municipios_municipio_id",
                table: "domicilios_proveedor",
                column: "id_municipio",
                principalTable: "municipios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_emisores_fiscales_unidades_negocio_id_unidad_negocio",
                table: "emisores_fiscales",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_unidades_negocio_unidades_negocio_unidad_negoci",
                table: "proveedores_unidades_negocio",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_unidades_negocio_unidades_negocio_unidad_negocio_id",
                table: "clientes_unidades_negocio");

            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_cliente_municipios_municipio_id",
                table: "domicilios_cliente");

            migrationBuilder.DropForeignKey(
                name: "fk_domicilios_proveedor_municipios_municipio_id",
                table: "domicilios_proveedor");

            migrationBuilder.DropForeignKey(
                name: "fk_emisores_fiscales_unidades_negocio_id_unidad_negocio",
                table: "emisores_fiscales");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_unidades_negocio_unidades_negocio_unidad_negoci",
                table: "proveedores_unidades_negocio");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_unidades_negocio_unidad_negocio_unidad_negocio_id",
                table: "clientes_unidades_negocio",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_cliente_municipio_municipio_id",
                table: "domicilios_cliente",
                column: "id_municipio",
                principalTable: "municipios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_domicilios_proveedor_municipio_municipio_id",
                table: "domicilios_proveedor",
                column: "id_municipio",
                principalTable: "municipios",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_emisores_fiscales_unidad_negocio_id_unidad_negocio",
                table: "emisores_fiscales",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_unidades_negocio_unidad_negocio_unidad_negocio_",
                table: "proveedores_unidades_negocio",
                column: "id_unidad_negocio",
                principalTable: "unidades_negocio",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
