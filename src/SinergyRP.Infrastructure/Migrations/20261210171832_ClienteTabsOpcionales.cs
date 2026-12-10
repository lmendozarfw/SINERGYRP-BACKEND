using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ClienteTabsOpcionales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "id_uso_cfdi_predeterminado",
                table: "clientes",
                newName: "uso_cfdi_predeterminado_id");

            migrationBuilder.RenameColumn(
                name: "id_tipo_iva",
                table: "clientes",
                newName: "tipo_iva_id");

            migrationBuilder.RenameColumn(
                name: "id_regimen_fiscal",
                table: "clientes",
                newName: "regimen_fiscal_id");

            migrationBuilder.RenameColumn(
                name: "id_organizacion",
                table: "clientes",
                newName: "organizacion_id");

            migrationBuilder.RenameColumn(
                name: "id_metodo_pago_predeterminado",
                table: "clientes",
                newName: "metodo_pago_predeterminado_id");

            migrationBuilder.RenameColumn(
                name: "id_forma_pago_predeterminada",
                table: "clientes",
                newName: "forma_pago_predeterminada_id");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "clientes",
                newName: "fecha_creacion");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "clientes",
                newName: "fecha_actualizacion");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_id_organizacion_rfc",
                table: "clientes",
                newName: "ix_clientes_organizacion_id_rfc");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_id_organizacion_codigo",
                table: "clientes",
                newName: "ix_clientes_organizacion_id_codigo");

            migrationBuilder.AlterColumn<bool>(
                name: "aplica_persona_moral",
                table: "usos_cfdi_sat",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "aplica_persona_fisica",
                table: "usos_cfdi_sat",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "tipo_persona",
                table: "clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "tipo_iva_id",
                table: "clientes",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "regimen_fiscal_id",
                table: "clientes",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_tipo_iva_id",
                table: "clientes",
                column: "tipo_iva_id");

            migrationBuilder.AddForeignKey(
                name: "fk_clientes_tipo_iva_tipo_iva_id",
                table: "clientes",
                column: "tipo_iva_id",
                principalTable: "tipos_iva",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clientes_tipo_iva_tipo_iva_id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_tipo_iva_id",
                table: "clientes");

            migrationBuilder.RenameColumn(
                name: "uso_cfdi_predeterminado_id",
                table: "clientes",
                newName: "id_uso_cfdi_predeterminado");

            migrationBuilder.RenameColumn(
                name: "tipo_iva_id",
                table: "clientes",
                newName: "id_tipo_iva");

            migrationBuilder.RenameColumn(
                name: "regimen_fiscal_id",
                table: "clientes",
                newName: "id_regimen_fiscal");

            migrationBuilder.RenameColumn(
                name: "organizacion_id",
                table: "clientes",
                newName: "id_organizacion");

            migrationBuilder.RenameColumn(
                name: "metodo_pago_predeterminado_id",
                table: "clientes",
                newName: "id_metodo_pago_predeterminado");

            migrationBuilder.RenameColumn(
                name: "forma_pago_predeterminada_id",
                table: "clientes",
                newName: "id_forma_pago_predeterminada");

            migrationBuilder.RenameColumn(
                name: "fecha_creacion",
                table: "clientes",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizacion",
                table: "clientes",
                newName: "actualizado_en");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_organizacion_id_rfc",
                table: "clientes",
                newName: "ix_clientes_id_organizacion_rfc");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_organizacion_id_codigo",
                table: "clientes",
                newName: "ix_clientes_id_organizacion_codigo");

            migrationBuilder.AlterColumn<bool>(
                name: "aplica_persona_moral",
                table: "usos_cfdi_sat",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "aplica_persona_fisica",
                table: "usos_cfdi_sat",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "tipo_persona",
                table: "clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "id_tipo_iva",
                table: "clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "id_regimen_fiscal",
                table: "clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
