using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjusteModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_forma_pago_sat_forma_pago_predeterminada_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_metodo_pago_sat_metodo_pago_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_regimen_fiscal_regimen_fiscal_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_uso_cfdi_sat_uso_cfdi_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_emisores_fiscales_regimen_fiscal_id_regimen_fiscal",
                table: "emisores_fiscales");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_forma_pago_sat_forma_pago_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_metodo_pago_sat_metodo_pago_predeterminado_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_regimen_fiscal_regimen_fiscal_id",
                table: "proveedores");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_formas_pago_sat_forma_pago_predeterminada_id",
                table: "clientes",
                column: "id_forma_pago_predeterminada",
                principalTable: "formas_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_metodos_pago_sat_metodo_pago_predeterminado_id",
                table: "clientes",
                column: "id_metodo_pago_predeterminado",
                principalTable: "metodos_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_regimenes_fiscales_regimen_fiscal_id",
                table: "clientes",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_usos_cfdi_sat_uso_cfdi_predeterminado_id",
                table: "clientes",
                column: "id_uso_cfdi_predeterminado",
                principalTable: "usos_cfdi_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_emisores_fiscales_regimenes_fiscales_id_regimen_fiscal",
                table: "emisores_fiscales",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_formas_pago_sat_forma_pago_predeterminada_id",
                table: "proveedores",
                column: "id_forma_pago_predeterminada",
                principalTable: "formas_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_metodos_pago_sat_metodo_pago_predeterminado_id",
                table: "proveedores",
                column: "id_metodo_pago_predeterminado",
                principalTable: "metodos_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_regimenes_fiscales_regimen_fiscal_id",
                table: "proveedores",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_formas_pago_sat_forma_pago_predeterminada_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_metodos_pago_sat_metodo_pago_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_regimenes_fiscales_regimen_fiscal_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_clientes_usos_cfdi_sat_uso_cfdi_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropForeignKey(
                name: "fk_emisores_fiscales_regimenes_fiscales_id_regimen_fiscal",
                table: "emisores_fiscales");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_formas_pago_sat_forma_pago_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_metodos_pago_sat_metodo_pago_predeterminado_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_regimenes_fiscales_regimen_fiscal_id",
                table: "proveedores");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_forma_pago_sat_forma_pago_predeterminada_id",
                table: "clientes",
                column: "id_forma_pago_predeterminada",
                principalTable: "formas_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_metodo_pago_sat_metodo_pago_predeterminado_id",
                table: "clientes",
                column: "id_metodo_pago_predeterminado",
                principalTable: "metodos_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_regimen_fiscal_regimen_fiscal_id",
                table: "clientes",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_uso_cfdi_sat_uso_cfdi_predeterminado_id",
                table: "clientes",
                column: "id_uso_cfdi_predeterminado",
                principalTable: "usos_cfdi_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_emisores_fiscales_regimen_fiscal_id_regimen_fiscal",
                table: "emisores_fiscales",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_forma_pago_sat_forma_pago_predeterminada_id",
                table: "proveedores",
                column: "id_forma_pago_predeterminada",
                principalTable: "formas_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_metodo_pago_sat_metodo_pago_predeterminado_id",
                table: "proveedores",
                column: "id_metodo_pago_predeterminado",
                principalTable: "metodos_pago_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_regimen_fiscal_regimen_fiscal_id",
                table: "proveedores",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
