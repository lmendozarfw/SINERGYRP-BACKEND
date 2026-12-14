using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GlobalizarMonedasTiposCambio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_monedas_organizaciones_id_organizacion",
                table: "monedas");

            migrationBuilder.DropForeignKey(
                name: "fk_tipos_cambio_organizaciones_id_organizacion",
                table: "tipos_cambio");

            migrationBuilder.DropIndex(
                name: "ix_tipos_cambio_id_moneda_origen",
                table: "tipos_cambio");

            migrationBuilder.DropIndex(
                name: "ix_tipos_cambio_id_organizacion_id_moneda_origen_id_moneda_des",
                table: "tipos_cambio");

            migrationBuilder.DropIndex(
                name: "ix_monedas_id_organizacion_codigo",
                table: "monedas");

            migrationBuilder.DropColumn(
                name: "id_organizacion",
                table: "tipos_cambio");

            migrationBuilder.DropColumn(
                name: "id_organizacion",
                table: "monedas");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "monedas",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "monedas",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "ix_tipos_cambio_id_moneda_origen_id_moneda_destino_fecha",
                table: "tipos_cambio",
                columns: new[] { "id_moneda_origen", "id_moneda_destino", "fecha" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_monedas_codigo",
                table: "monedas",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_tipos_cambio_id_moneda_origen_id_moneda_destino_fecha",
                table: "tipos_cambio");

            migrationBuilder.DropIndex(
                name: "ix_monedas_codigo",
                table: "monedas");

            migrationBuilder.AddColumn<int>(
                name: "id_organizacion",
                table: "tipos_cambio",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "monedas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "monedas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<int>(
                name: "id_organizacion",
                table: "monedas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_tipos_cambio_id_moneda_origen",
                table: "tipos_cambio",
                column: "id_moneda_origen");

            migrationBuilder.CreateIndex(
                name: "ix_tipos_cambio_id_organizacion_id_moneda_origen_id_moneda_des",
                table: "tipos_cambio",
                columns: new[] { "id_organizacion", "id_moneda_origen", "id_moneda_destino", "fecha" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_monedas_id_organizacion_codigo",
                table: "monedas",
                columns: new[] { "id_organizacion", "codigo" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_monedas_organizaciones_id_organizacion",
                table: "monedas",
                column: "id_organizacion",
                principalTable: "organizaciones",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_tipos_cambio_organizaciones_id_organizacion",
                table: "tipos_cambio",
                column: "id_organizacion",
                principalTable: "organizaciones",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
