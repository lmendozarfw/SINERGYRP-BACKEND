using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CuentasBancariasOrganizacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cuentas_bancarias_organizacion",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    id_unidad_negocio = table.Column<int>(type: "integer", nullable: true),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    banco = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nombre_cuenta = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    titular_cuenta = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    numero_cuenta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    clabe = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: true),
                    swift = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    id_moneda = table.Column<int>(type: "integer", nullable: false),
                    cuenta_contable = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false),
                    observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cuentas_bancarias_organizacion", x => x.id);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_organizacion_monedas_id_moneda",
                        column: x => x.id_moneda,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_organizacion_organizaciones_id_organizaci",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_organizacion_unidades_negocio_id_unidad_n",
                        column: x => x.id_unidad_negocio,
                        principalTable: "unidades_negocio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_organizacion_id_moneda",
                table: "cuentas_bancarias_organizacion",
                column: "id_moneda");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_organizacion_id_organizacion_clabe",
                table: "cuentas_bancarias_organizacion",
                columns: new[] { "id_organizacion", "clabe" },
                unique: true,
                filter: "clabe IS NOT NULL AND fecha_eliminacion IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_organizacion_id_organizacion_codigo",
                table: "cuentas_bancarias_organizacion",
                columns: new[] { "id_organizacion", "codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_organizacion_id_unidad_negocio",
                table: "cuentas_bancarias_organizacion",
                column: "id_unidad_negocio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cuentas_bancarias_organizacion");
        }
    }
}
