using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CatalogosImpuestosSat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "catalogo_impuestos_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    aplica_retencion = table.Column<bool>(type: "boolean", nullable: false),
                    aplica_traslado = table.Column<bool>(type: "boolean", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalogo_impuestos_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "catalogo_tipos_factor_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalogo_tipos_factor_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "catalogo_tasas_cuotas_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tipo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    valor_minimo = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true),
                    valor_maximo = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true),
                    impuesto_sat_id = table.Column<int>(type: "integer", nullable: false),
                    tipo_factor_sat_id = table.Column<int>(type: "integer", nullable: false),
                    aplica_traslado = table.Column<bool>(type: "boolean", nullable: false),
                    aplica_retencion = table.Column<bool>(type: "boolean", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_catalogo_tasas_cuotas_sat", x => x.id);
                    table.ForeignKey(
                        name: "fk_catalogo_tasas_cuotas_sat_catalogo_impuestos_sat_impuesto_s",
                        column: x => x.impuesto_sat_id,
                        principalTable: "catalogo_impuestos_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_catalogo_tasas_cuotas_sat_tipos_factor_sat_tipo_factor_sat_",
                        column: x => x.tipo_factor_sat_id,
                        principalTable: "catalogo_tipos_factor_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_catalogo_impuestos_sat_codigo",
                table: "catalogo_impuestos_sat",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_catalogo_tasas_cuotas_sat_impuesto_sat_id",
                table: "catalogo_tasas_cuotas_sat",
                column: "impuesto_sat_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalogo_tasas_cuotas_sat_tipo_factor_sat_id",
                table: "catalogo_tasas_cuotas_sat",
                column: "tipo_factor_sat_id");

            migrationBuilder.CreateIndex(
                name: "ix_catalogo_tasas_cuotas_sat_tipo_valor_minimo_valor_maximo_im",
                table: "catalogo_tasas_cuotas_sat",
                columns: new[] { "tipo", "valor_minimo", "valor_maximo", "impuesto_sat_id", "tipo_factor_sat_id", "aplica_traslado", "aplica_retencion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_catalogo_tipos_factor_sat_codigo",
                table: "catalogo_tipos_factor_sat",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "catalogo_tasas_cuotas_sat");

            migrationBuilder.DropTable(
                name: "catalogo_impuestos_sat");

            migrationBuilder.DropTable(
                name: "catalogo_tipos_factor_sat");
        }
    }
}
