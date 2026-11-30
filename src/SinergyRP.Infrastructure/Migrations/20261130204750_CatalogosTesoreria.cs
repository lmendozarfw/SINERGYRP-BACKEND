using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CatalogosTesoreria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "formas_pago_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_formas_pago_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "metodos_pago_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_metodos_pago_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "monedas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    decimales = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_monedas", x => x.id);
                    table.ForeignKey(
                        name: "fk_monedas_organizaciones_id_organizacion",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "paises",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    codigo_moneda = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_paises", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "productos_servicios_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    fecha_inicio_vigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_fin_vigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_productos_servicios_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "regimenes_fiscales_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    aplica_persona_fisica = table.Column<bool>(type: "boolean", nullable: false),
                    aplica_persona_moral = table.Column<bool>(type: "boolean", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_regimenes_fiscales_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tipos_relacion_cfdi_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tipos_relacion_cfdi_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "unidades_medida_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: true),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    fecha_inicio_vigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_fin_vigencia = table.Column<DateOnly>(type: "date", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unidades_medida_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "unidades_negocio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unidades_negocio", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usos_cfdi_sat",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    aplica_persona_fisica = table.Column<bool>(type: "boolean", nullable: true),
                    aplica_persona_moral = table.Column<bool>(type: "boolean", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usos_cfdi_sat", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tipos_cambio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_moneda_origen = table.Column<int>(type: "integer", nullable: false),
                    id_moneda_destino = table.Column<int>(type: "integer", nullable: false),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    tipo_cambio = table.Column<decimal>(type: "numeric(19,8)", precision: 19, scale: 8, nullable: false),
                    fuente = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tipos_cambio", x => x.id);
                    table.ForeignKey(
                        name: "fk_tipos_cambio_monedas_id_moneda_destino",
                        column: x => x.id_moneda_destino,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tipos_cambio_monedas_id_moneda_origen",
                        column: x => x.id_moneda_origen,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tipos_cambio_organizaciones_id_organizacion",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "estados",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    id_pais = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estados", x => x.id);
                    table.ForeignKey(
                        name: "fk_estados_paises_id_pais",
                        column: x => x.id_pais,
                        principalTable: "paises",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "emisores_fiscales",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    id_unidad_negocio = table.Column<int>(type: "integer", nullable: true),
                    rfc = table.Column<string>(type: "text", nullable: false),
                    razon_social = table.Column<string>(type: "text", nullable: false),
                    id_regimen_fiscal = table.Column<int>(type: "integer", nullable: false),
                    codigo_postal_expedicion = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emisores_fiscales", x => x.id);
                    table.ForeignKey(
                        name: "fk_emisores_fiscales_organizaciones_id_organizacion",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_emisores_fiscales_regimen_fiscal_id_regimen_fiscal",
                        column: x => x.id_regimen_fiscal,
                        principalTable: "regimenes_fiscales_sat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_emisores_fiscales_unidad_negocio_id_unidad_negocio",
                        column: x => x.id_unidad_negocio,
                        principalTable: "unidades_negocio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "municipios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    id_estado = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_municipios", x => x.id);
                    table.ForeignKey(
                        name: "fk_municipios_estados_id_estado",
                        column: x => x.id_estado,
                        principalTable: "estados",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_emisores_fiscales_id_organizacion_rfc",
                table: "emisores_fiscales",
                columns: new[] { "id_organizacion", "rfc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_emisores_fiscales_id_regimen_fiscal",
                table: "emisores_fiscales",
                column: "id_regimen_fiscal");

            migrationBuilder.CreateIndex(
                name: "ix_emisores_fiscales_id_unidad_negocio",
                table: "emisores_fiscales",
                column: "id_unidad_negocio");

            migrationBuilder.CreateIndex(
                name: "ix_estados_id_id_pais",
                table: "estados",
                columns: new[] { "id", "id_pais" });

            migrationBuilder.CreateIndex(
                name: "ix_estados_id_pais",
                table: "estados",
                column: "id_pais");

            migrationBuilder.CreateIndex(
                name: "ix_formas_pago_sat_id",
                table: "formas_pago_sat",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "ix_metodos_pago_sat_codigo",
                table: "metodos_pago_sat",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_monedas_id_organizacion_codigo",
                table: "monedas",
                columns: new[] { "id_organizacion", "codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_municipios_id_estado",
                table: "municipios",
                column: "id_estado");

            migrationBuilder.CreateIndex(
                name: "ix_municipios_id_id_estado",
                table: "municipios",
                columns: new[] { "id", "id_estado" });

            migrationBuilder.CreateIndex(
                name: "ix_paises_id",
                table: "paises",
                column: "id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_productos_servicios_sat_codigo",
                table: "productos_servicios_sat",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_regimenes_fiscales_sat_id",
                table: "regimenes_fiscales_sat",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "ix_tipos_cambio_id_moneda_destino",
                table: "tipos_cambio",
                column: "id_moneda_destino");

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
                name: "ix_tipos_relacion_cfdi_sat_codigo",
                table: "tipos_relacion_cfdi_sat",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unidades_medida_sat_codigo",
                table: "unidades_medida_sat",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unidades_negocio_codigo_id_organizacion",
                table: "unidades_negocio",
                columns: new[] { "codigo", "id_organizacion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usos_cfdi_sat_codigo",
                table: "usos_cfdi_sat",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emisores_fiscales");

            migrationBuilder.DropTable(
                name: "formas_pago_sat");

            migrationBuilder.DropTable(
                name: "metodos_pago_sat");

            migrationBuilder.DropTable(
                name: "municipios");

            migrationBuilder.DropTable(
                name: "productos_servicios_sat");

            migrationBuilder.DropTable(
                name: "tipos_cambio");

            migrationBuilder.DropTable(
                name: "tipos_relacion_cfdi_sat");

            migrationBuilder.DropTable(
                name: "unidades_medida_sat");

            migrationBuilder.DropTable(
                name: "usos_cfdi_sat");

            migrationBuilder.DropTable(
                name: "regimenes_fiscales_sat");

            migrationBuilder.DropTable(
                name: "unidades_negocio");

            migrationBuilder.DropTable(
                name: "estados");

            migrationBuilder.DropTable(
                name: "monedas");

            migrationBuilder.DropTable(
                name: "paises");
        }
    }
}
