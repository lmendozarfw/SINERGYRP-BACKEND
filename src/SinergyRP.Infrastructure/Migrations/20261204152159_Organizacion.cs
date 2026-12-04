using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Organizacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_restricciones_acceso_excepciones_restriccion_acceso_restric",
                table: "restricciones_acceso_excepciones");

            migrationBuilder.DropForeignKey(
                name: "fk_restricciones_acceso_usuarios_restriccion_acceso_restriccio",
                table: "restricciones_acceso_usuarios");

            migrationBuilder.DropTable(
                name: "restriccion_acceso");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_organizacion_id_rfc",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_clientes_organizacion_id_rfc",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "banco",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "clabe",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "moneda",
                table: "proveedores");

            migrationBuilder.RenameColumn(
                name: "organizacion_id",
                table: "proveedores",
                newName: "id_organizacion");

            migrationBuilder.RenameColumn(
                name: "fecha_creacion",
                table: "proveedores",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizacion",
                table: "proveedores",
                newName: "actualizado_en");

            migrationBuilder.RenameColumn(
                name: "requiere_contrarrecibo",
                table: "proveedores",
                newName: "es_pago_contrarecibo");

            migrationBuilder.RenameIndex(
                name: "ix_proveedores_organizacion_id_codigo",
                table: "proveedores",
                newName: "ix_proveedores_id_organizacion_codigo");

            migrationBuilder.RenameColumn(
                name: "organizacion_id",
                table: "clientes",
                newName: "id_organizacion");

            migrationBuilder.RenameColumn(
                name: "fecha_creacion",
                table: "clientes",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizacion",
                table: "clientes",
                newName: "actualizado_en");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_organizacion_id_codigo",
                table: "clientes",
                newName: "ix_clientes_id_organizacion_codigo");

            migrationBuilder.AlterColumn<string>(
                name: "rfc",
                table: "proveedores",
                type: "character varying(13)",
                maxLength: 13,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(13)",
                oldMaxLength: 13);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "proveedores",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "cuenta_contable",
                table: "proveedores",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "dias_credito",
                table: "proveedores",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_alta",
                table: "proveedores",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "id_forma_pago_predeterminada",
                table: "proveedores",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_metodo_pago_predeterminado",
                table: "proveedores",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_moneda_predeterminada",
                table: "proveedores",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_regimen_fiscal",
                table: "proveedores",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "identificador_fiscal_extranjero",
                table: "proveedores",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "limite_credito",
                table: "proveedores",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "observaciones",
                table: "proveedores",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tipo_persona",
                table: "proveedores",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "descuento",
                table: "facturas_proveedor",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "estado_validacion_cfdi",
                table: "facturas_proveedor",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_recepcion",
                table: "facturas_proveedor",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_moneda",
                table: "facturas_proveedor",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_unidad_negocio",
                table: "facturas_proveedor",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "impuestos_retenidos",
                table: "facturas_proveedor",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "origen",
                table: "facturas_proveedor",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "referencia_proveedor",
                table: "facturas_proveedor",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rfc_emisor_cfdi",
                table: "facturas_proveedor",
                type: "character varying(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rfc_receptor_cfdi",
                table: "facturas_proveedor",
                type: "character varying(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "total_moneda_base",
                table: "facturas_proveedor",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "descuento",
                table: "documentos_cobro",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "exportacion",
                table: "documentos_cobro",
                type: "character varying(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "id_emisor_fiscal",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_forma_pago_sat",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_metodo_pago_sat",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_moneda",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_unidad_negocio",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_uso_cfdi_sat",
                table: "documentos_cobro",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "impuestos_retenidos",
                table: "documentos_cobro",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "impuestos_trasladados",
                table: "documentos_cobro",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "lugar_expedicion",
                table: "documentos_cobro",
                type: "character varying(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "origen",
                table: "documentos_cobro",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "total_moneda_base",
                table: "documentos_cobro",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "rfc",
                table: "clientes",
                type: "character varying(13)",
                maxLength: 13,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(13)",
                oldMaxLength: 13);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "clientes",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "cuenta_contable",
                table: "clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "dias_credito",
                table: "clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_forma_pago_predeterminada",
                table: "clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_metodo_pago_predeterminado",
                table: "clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "id_regimen_fiscal",
                table: "clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "id_tipo_iva",
                table: "clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "id_uso_cfdi_predeterminado",
                table: "clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "identificador_fiscal_extranjero",
                table: "clientes",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "limite_credito",
                table: "clientes",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "observaciones",
                table: "clientes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tipo_persona",
                table: "clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "clientes_unidades_negocio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: false),
                    id_unidad_negocio = table.Column<int>(type: "integer", nullable: false),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clientes_unidades_negocio", x => x.id);
                    table.ForeignKey(
                        name: "fk_clientes_unidades_negocio_clientes_cliente_id",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_clientes_unidades_negocio_unidad_negocio_unidad_negocio_id",
                        column: x => x.id_unidad_negocio,
                        principalTable: "unidades_negocio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "contactos_cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    puesto = table.Column<string>(type: "text", nullable: true),
                    tipo_contacto = table.Column<string>(type: "text", nullable: true),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contactos_cliente", x => x.id);
                    table.ForeignKey(
                        name: "fk_contactos_cliente_clientes_cliente_id",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contactos_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_proveedor = table.Column<int>(type: "integer", nullable: false),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    puesto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    tipo_contacto = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    telefono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contactos_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_contactos_proveedor_proveedores_proveedor_id",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cuentas_bancarias_cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: false),
                    banco = table.Column<string>(type: "text", nullable: false),
                    nombre_cuenta = table.Column<string>(type: "text", nullable: true),
                    titular_cuenta = table.Column<string>(type: "text", nullable: false),
                    numero_cuenta = table.Column<string>(type: "text", nullable: true),
                    clabe = table.Column<string>(type: "text", nullable: true),
                    id_moneda = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    observaciones = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cuentas_bancarias_cliente", x => x.id);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_cliente_clientes_cliente_id",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_cliente_monedas_moneda_id",
                        column: x => x.id_moneda,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cuentas_bancarias_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_proveedor = table.Column<int>(type: "integer", nullable: false),
                    banco = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nombre_cuenta = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    titular_cuenta = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    numero_cuenta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    clabe = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: true),
                    id_moneda = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    swift = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cuentas_bancarias_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_proveedor_monedas_moneda_id",
                        column: x => x.id_moneda,
                        principalTable: "monedas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cuentas_bancarias_proveedor_proveedores_proveedor_id",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "domicilios_cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: false),
                    tipo_domicilio = table.Column<string>(type: "text", nullable: false),
                    alias = table.Column<string>(type: "text", nullable: true),
                    nombre_receptor = table.Column<string>(type: "text", nullable: true),
                    calle = table.Column<string>(type: "text", nullable: false),
                    numero_exterior = table.Column<string>(type: "text", nullable: false),
                    numero_interior = table.Column<string>(type: "text", nullable: true),
                    colonia = table.Column<string>(type: "text", nullable: false),
                    codigo_postal = table.Column<string>(type: "text", nullable: false),
                    localidad = table.Column<string>(type: "text", nullable: false),
                    id_municipio = table.Column<int>(type: "integer", nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    referencias = table.Column<string>(type: "text", nullable: true),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_domicilios_cliente", x => x.id);
                    table.ForeignKey(
                        name: "fk_domicilios_cliente_clientes_cliente_id",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_domicilios_cliente_municipio_municipio_id",
                        column: x => x.id_municipio,
                        principalTable: "municipios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "domicilios_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_proveedor = table.Column<int>(type: "integer", nullable: false),
                    tipo_domicilio = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    alias = table.Column<string>(type: "text", nullable: true),
                    calle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    numero_exterior = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    numero_interior = table.Column<string>(type: "text", nullable: true),
                    colonia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    codigo_postal = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    localidad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    id_municipio = table.Column<int>(type: "integer", nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    referencias = table.Column<string>(type: "text", nullable: true),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_domicilios_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_domicilios_proveedor_municipio_municipio_id",
                        column: x => x.id_municipio,
                        principalTable: "municipios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_domicilios_proveedor_proveedores_proveedor_id",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "proveedores_unidades_negocio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_proveedor = table.Column<int>(type: "integer", nullable: false),
                    id_unidad_negocio = table.Column<int>(type: "integer", nullable: false),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_proveedores_unidades_negocio", x => x.id);
                    table.ForeignKey(
                        name: "fk_proveedores_unidades_negocio_proveedores_proveedor_id",
                        column: x => x.id_proveedor,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_proveedores_unidades_negocio_unidad_negocio_unidad_negocio_",
                        column: x => x.id_unidad_negocio,
                        principalTable: "unidades_negocio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "restricciones_acceso",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    mensaje = table.Column<string>(type: "text", nullable: false),
                    inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    alcance = table.Column<int>(type: "integer", nullable: false),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restricciones_acceso", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tipos_iva",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    tasa = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tipos_iva", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_forma_pago_predeterminada_id",
                table: "proveedores",
                column: "id_forma_pago_predeterminada");

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_id_organizacion_rfc",
                table: "proveedores",
                columns: new[] { "id_organizacion", "rfc" });

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_metodo_pago_predeterminado_id",
                table: "proveedores",
                column: "id_metodo_pago_predeterminado");

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_moneda_predeterminada_id",
                table: "proveedores",
                column: "id_moneda_predeterminada");

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_regimen_fiscal_id",
                table: "proveedores",
                column: "id_regimen_fiscal");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_forma_pago_predeterminada_id",
                table: "clientes",
                column: "id_forma_pago_predeterminada");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_id_organizacion_rfc",
                table: "clientes",
                columns: new[] { "id_organizacion", "rfc" });

            migrationBuilder.CreateIndex(
                name: "ix_clientes_metodo_pago_predeterminado_id",
                table: "clientes",
                column: "id_metodo_pago_predeterminado");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_regimen_fiscal_id",
                table: "clientes",
                column: "id_regimen_fiscal");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_uso_cfdi_predeterminado_id",
                table: "clientes",
                column: "id_uso_cfdi_predeterminado");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_unidades_negocio_id_cliente_id_unidad_negocio",
                table: "clientes_unidades_negocio",
                columns: new[] { "id_cliente", "id_unidad_negocio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_unidades_negocio_unidad_negocio_id",
                table: "clientes_unidades_negocio",
                column: "id_unidad_negocio");

            migrationBuilder.CreateIndex(
                name: "ix_contactos_cliente_cliente_id",
                table: "contactos_cliente",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "ix_contactos_proveedor_proveedor_id",
                table: "contactos_proveedor",
                column: "id_proveedor");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_cliente_cliente_id",
                table: "cuentas_bancarias_cliente",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_cliente_moneda_id",
                table: "cuentas_bancarias_cliente",
                column: "id_moneda");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_proveedor_moneda_id",
                table: "cuentas_bancarias_proveedor",
                column: "id_moneda");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_bancarias_proveedor_proveedor_id",
                table: "cuentas_bancarias_proveedor",
                column: "id_proveedor");

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_cliente_cliente_id",
                table: "domicilios_cliente",
                column: "id_cliente");

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_cliente_municipio_id",
                table: "domicilios_cliente",
                column: "id_municipio");

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_proveedor_municipio_id",
                table: "domicilios_proveedor",
                column: "id_municipio");

            migrationBuilder.CreateIndex(
                name: "ix_domicilios_proveedor_proveedor_id",
                table: "domicilios_proveedor",
                column: "id_proveedor");

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_unidades_negocio_id_proveedor_id_unidad_negocio",
                table: "proveedores_unidades_negocio",
                columns: new[] { "id_proveedor", "id_unidad_negocio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_unidades_negocio_unidad_negocio_id",
                table: "proveedores_unidades_negocio",
                column: "id_unidad_negocio");

            migrationBuilder.CreateIndex(
                name: "ix_tipos_iva_codigo",
                table: "tipos_iva",
                column: "codigo",
                unique: true);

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
                name: "fk_proveedores_monedas_moneda_predeterminada_id",
                table: "proveedores",
                column: "id_moneda_predeterminada",
                principalTable: "monedas",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_proveedores_regimen_fiscal_regimen_fiscal_id",
                table: "proveedores",
                column: "id_regimen_fiscal",
                principalTable: "regimenes_fiscales_sat",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_restricciones_acceso_excepciones_restricciones_acceso_restr",
                table: "restricciones_acceso_excepciones",
                column: "restriccion_acceso_id",
                principalTable: "restricciones_acceso",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_restricciones_acceso_usuarios_restricciones_acceso_restricc",
                table: "restricciones_acceso_usuarios",
                column: "restriccion_acceso_id",
                principalTable: "restricciones_acceso",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "fk_proveedores_forma_pago_sat_forma_pago_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_metodo_pago_sat_metodo_pago_predeterminado_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_monedas_moneda_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_proveedores_regimen_fiscal_regimen_fiscal_id",
                table: "proveedores");

            migrationBuilder.DropForeignKey(
                name: "fk_restricciones_acceso_excepciones_restricciones_acceso_restr",
                table: "restricciones_acceso_excepciones");

            migrationBuilder.DropForeignKey(
                name: "fk_restricciones_acceso_usuarios_restricciones_acceso_restricc",
                table: "restricciones_acceso_usuarios");

            migrationBuilder.DropTable(
                name: "clientes_unidades_negocio");

            migrationBuilder.DropTable(
                name: "contactos_cliente");

            migrationBuilder.DropTable(
                name: "contactos_proveedor");

            migrationBuilder.DropTable(
                name: "cuentas_bancarias_cliente");

            migrationBuilder.DropTable(
                name: "cuentas_bancarias_proveedor");

            migrationBuilder.DropTable(
                name: "domicilios_cliente");

            migrationBuilder.DropTable(
                name: "domicilios_proveedor");

            migrationBuilder.DropTable(
                name: "proveedores_unidades_negocio");

            migrationBuilder.DropTable(
                name: "restricciones_acceso");

            migrationBuilder.DropTable(
                name: "tipos_iva");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_forma_pago_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_id_organizacion_rfc",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_metodo_pago_predeterminado_id",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_moneda_predeterminada_id",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_proveedores_regimen_fiscal_id",
                table: "proveedores");

            migrationBuilder.DropIndex(
                name: "ix_clientes_forma_pago_predeterminada_id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_id_organizacion_rfc",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_metodo_pago_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_regimen_fiscal_id",
                table: "clientes");

            migrationBuilder.DropIndex(
                name: "ix_clientes_uso_cfdi_predeterminado_id",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "cuenta_contable",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "dias_credito",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "fecha_alta",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "id_forma_pago_predeterminada",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "id_metodo_pago_predeterminado",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "id_moneda_predeterminada",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "id_regimen_fiscal",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "identificador_fiscal_extranjero",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "limite_credito",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "observaciones",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "tipo_persona",
                table: "proveedores");

            migrationBuilder.DropColumn(
                name: "descuento",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "estado_validacion_cfdi",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "fecha_recepcion",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "id_moneda",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "id_unidad_negocio",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "impuestos_retenidos",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "origen",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "referencia_proveedor",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "rfc_emisor_cfdi",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "rfc_receptor_cfdi",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "total_moneda_base",
                table: "facturas_proveedor");

            migrationBuilder.DropColumn(
                name: "descuento",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "exportacion",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_emisor_fiscal",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_forma_pago_sat",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_metodo_pago_sat",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_moneda",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_unidad_negocio",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "id_uso_cfdi_sat",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "impuestos_retenidos",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "impuestos_trasladados",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "lugar_expedicion",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "origen",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "total_moneda_base",
                table: "documentos_cobro");

            migrationBuilder.DropColumn(
                name: "cuenta_contable",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "dias_credito",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "id_forma_pago_predeterminada",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "id_metodo_pago_predeterminado",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "id_regimen_fiscal",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "id_tipo_iva",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "id_uso_cfdi_predeterminado",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "identificador_fiscal_extranjero",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "limite_credito",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "observaciones",
                table: "clientes");

            migrationBuilder.DropColumn(
                name: "tipo_persona",
                table: "clientes");

            migrationBuilder.RenameColumn(
                name: "id_organizacion",
                table: "proveedores",
                newName: "organizacion_id");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "proveedores",
                newName: "fecha_creacion");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "proveedores",
                newName: "fecha_actualizacion");

            migrationBuilder.RenameColumn(
                name: "es_pago_contrarecibo",
                table: "proveedores",
                newName: "requiere_contrarrecibo");

            migrationBuilder.RenameIndex(
                name: "ix_proveedores_id_organizacion_codigo",
                table: "proveedores",
                newName: "ix_proveedores_organizacion_id_codigo");

            migrationBuilder.RenameColumn(
                name: "id_organizacion",
                table: "clientes",
                newName: "organizacion_id");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "clientes",
                newName: "fecha_creacion");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "clientes",
                newName: "fecha_actualizacion");

            migrationBuilder.RenameIndex(
                name: "ix_clientes_id_organizacion_codigo",
                table: "clientes",
                newName: "ix_clientes_organizacion_id_codigo");

            migrationBuilder.AlterColumn<string>(
                name: "rfc",
                table: "proveedores",
                type: "character varying(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(13)",
                oldMaxLength: 13,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "proveedores",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<string>(
                name: "banco",
                table: "proveedores",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "clabe",
                table: "proveedores",
                type: "character varying(18)",
                maxLength: 18,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "moneda",
                table: "proveedores",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "rfc",
                table: "clientes",
                type: "character varying(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(13)",
                oldMaxLength: 13,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "clientes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.CreateTable(
                name: "restriccion_acceso",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true),
                    alcance = table.Column<int>(type: "integer", nullable: false),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    mensaje = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restriccion_acceso", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_organizacion_id_rfc",
                table: "proveedores",
                columns: new[] { "organizacion_id", "rfc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_organizacion_id_rfc",
                table: "clientes",
                columns: new[] { "organizacion_id", "rfc" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_restricciones_acceso_excepciones_restriccion_acceso_restric",
                table: "restricciones_acceso_excepciones",
                column: "restriccion_acceso_id",
                principalTable: "restriccion_acceso",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_restricciones_acceso_usuarios_restriccion_acceso_restriccio",
                table: "restricciones_acceso_usuarios",
                column: "restriccion_acceso_id",
                principalTable: "restriccion_acceso",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
