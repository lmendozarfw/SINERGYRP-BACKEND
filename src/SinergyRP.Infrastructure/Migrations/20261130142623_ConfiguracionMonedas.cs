using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConfiguracionMonedas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_monedas_organizaciones_organizacion_id",
                table: "monedas");

            migrationBuilder.RenameColumn(
                name: "organizacion_id",
                table: "monedas",
                newName: "id_organizacion");

            migrationBuilder.RenameIndex(
                name: "ix_monedas_organizacion_id_codigo",
                table: "monedas",
                newName: "ix_monedas_id_organizacion_codigo");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "monedas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "monedas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3);

            migrationBuilder.AddForeignKey(
                name: "fk_monedas_organizaciones_id_organizacion",
                table: "monedas",
                column: "id_organizacion",
                principalTable: "organizaciones",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_monedas_organizaciones_id_organizacion",
                table: "monedas");

            migrationBuilder.RenameColumn(
                name: "id_organizacion",
                table: "monedas",
                newName: "organizacion_id");

            migrationBuilder.RenameIndex(
                name: "ix_monedas_id_organizacion_codigo",
                table: "monedas",
                newName: "ix_monedas_organizacion_id_codigo");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "monedas",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "monedas",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "fk_monedas_organizaciones_organizacion_id",
                table: "monedas",
                column: "organizacion_id",
                principalTable: "organizaciones",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
