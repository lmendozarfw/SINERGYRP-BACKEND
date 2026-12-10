using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConfiguracionConceptosCxc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "conceptos_movimiento_cxc",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    tipo = table.Column<int>(type: "integer", nullable: false),
                    naturaleza = table.Column<int>(type: "integer", nullable: false),
                    afecta_saldo_cliente = table.Column<bool>(type: "boolean", nullable: false),
                    afecta_saldo_proveedor = table.Column<bool>(type: "boolean", nullable: false),
                    genera_complemento_pago = table.Column<bool>(type: "boolean", nullable: false),
                    requiere_documento_origen = table.Column<bool>(type: "boolean", nullable: false),
                    cuenta_contable = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_conceptos_movimiento_cxc", x => x.id);
                    table.ForeignKey(
                        name: "fk_conceptos_movimiento_cxc_organizaciones_id_organizacion",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "configuraciones_cxc",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    dias_credito_predeterminado = table.Column<int>(type: "integer", nullable: true),
                    limite_credito_predeterminado = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                    id_moneda = table.Column<int>(type: "integer", nullable: true),
                    id_forma_pago_sat = table.Column<int>(type: "integer", nullable: true),
                    id_metodo_pago_sat = table.Column<int>(type: "integer", nullable: true),
                    id_uso_cfdi_sat = table.Column<int>(type: "integer", nullable: true),
                    cuenta_contable_clientes = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cuenta_contable_ingresos = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cuenta_contable_bancos = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    genera_cuenta_por_cobrar_al_facturar = table.Column<bool>(type: "boolean", nullable: false),
                    nota_credito_disminuye_saldo = table.Column<bool>(type: "boolean", nullable: false),
                    nota_cargo_incrementa_saldo = table.Column<bool>(type: "boolean", nullable: false),
                    cobro_exige_documento = table.Column<bool>(type: "boolean", nullable: false),
                    cobro_genera_complemento = table.Column<bool>(type: "boolean", nullable: false),
                    dia_primer_corte = table.Column<int>(type: "integer", nullable: false),
                    dia_segundo_corte = table.Column<int>(type: "integer", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_configuraciones_cxc", x => x.id);
                    table.ForeignKey(
                        name: "fk_configuraciones_cxc_formas_pago_sat_id_forma_pago_sat",
                        column: x => x.id_forma_pago_sat,
                        principalTable: "formas_pago_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_configuraciones_cxc_metodos_pago_sat_id_metodo_pago_sat",
                        column: x => x.id_metodo_pago_sat,
                        principalTable: "metodos_pago_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_configuraciones_cxc_monedas_id_moneda",
                        column: x => x.id_moneda,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_configuraciones_cxc_organizaciones_organizacion_id",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_configuraciones_cxc_usos_cfdi_sat_id_uso_cfdi_sat",
                        column: x => x.id_uso_cfdi_sat,
                        principalTable: "usos_cfdi_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_conceptos_movimiento_cxc_id_organizacion_codigo",
                table: "conceptos_movimiento_cxc",
                columns: new[] { "id_organizacion", "codigo" },
                unique: true,
                filter: "fecha_eliminacion IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_configuraciones_cxc_id_forma_pago_sat",
                table: "configuraciones_cxc",
                column: "id_forma_pago_sat");

            migrationBuilder.CreateIndex(
                name: "ix_configuraciones_cxc_id_metodo_pago_sat",
                table: "configuraciones_cxc",
                column: "id_metodo_pago_sat");

            migrationBuilder.CreateIndex(
                name: "ix_configuraciones_cxc_id_moneda",
                table: "configuraciones_cxc",
                column: "id_moneda");

            migrationBuilder.CreateIndex(
                name: "ix_configuraciones_cxc_id_uso_cfdi_sat",
                table: "configuraciones_cxc",
                column: "id_uso_cfdi_sat");

            migrationBuilder.CreateIndex(
                name: "ix_configuraciones_cxc_organizacion_id",
                table: "configuraciones_cxc",
                column: "id_organizacion",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "conceptos_movimiento_cxc");

            migrationBuilder.DropTable(
                name: "configuraciones_cxc");
        }
    }
}
