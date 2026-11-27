using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModuloAdministrativoCxpCxc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    rfc = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    razon_social = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    nombre_comercial = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clientes", x => x.id);
                    table.ForeignKey(
                        name: "fk_clientes_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "programaciones_cobro",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_programacion = table.Column<DateOnly>(type: "date", nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    monto_total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programaciones_cobro", x => x.id);
                    table.ForeignKey(
                        name: "fk_programaciones_cobro_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "programaciones_pago",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_programacion = table.Column<DateOnly>(type: "date", nullable: false),
                    dia_corrida = table.Column<int>(type: "integer", nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    monto_total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programaciones_pago", x => x.id);
                    table.ForeignKey(
                        name: "fk_programaciones_pago_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    rfc = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    razon_social = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    nombre_comercial = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    requiere_contrarrecibo = table.Column<bool>(type: "boolean", nullable: false),
                    clabe = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: true),
                    banco = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_proveedores", x => x.id);
                    table.ForeignKey(
                        name: "fk_proveedores_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cobros_cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_cobro = table.Column<DateOnly>(type: "date", nullable: false),
                    monto = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    referencia_bancaria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    complemento_pago_uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cobros_cliente", x => x.id);
                    table.ForeignKey(
                        name: "fk_cobros_cliente_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cobros_cliente_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "documentos_cobro",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    tipo_documento = table.Column<int>(type: "integer", nullable: false),
                    uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    serie = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_documento = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_vencimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    subtotal = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    iva = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    saldo_pendiente = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    ruta_archivo_pdf = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ruta_archivo_xml = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documentos_cobro", x => x.id);
                    table.ForeignKey(
                        name: "fk_documentos_cobro_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_documentos_cobro_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordenes_compra",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tipo_compra = table.Column<int>(type: "integer", nullable: false),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    fecha_orden = table.Column<DateOnly>(type: "date", nullable: false),
                    moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tipo_cambio = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    monto_total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenes_compra", x => x.id);
                    table.ForeignKey(
                        name: "fk_ordenes_compra_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ordenes_compra_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagos_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    programacion_pago_id = table.Column<int>(type: "integer", nullable: true),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_pago = table.Column<DateOnly>(type: "date", nullable: false),
                    monto = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    referencia_bancaria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pagos_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_pagos_proveedor_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pagos_proveedor_programaciones_pago_programacion_pago_id",
                        column: x => x.programacion_pago_id,
                        principalTable: "programaciones_pago",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_pagos_proveedor_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pagos_recurrentes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    proveedor_id = table.Column<int>(type: "integer", nullable: true),
                    concepto = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    monto_estimado = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    dia_programado = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pagos_recurrentes", x => x.id);
                    table.ForeignKey(
                        name: "fk_pagos_recurrentes_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pagos_recurrentes_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "aplicaciones_cobro_cliente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cobro_cliente_id = table.Column<int>(type: "integer", nullable: false),
                    documento_cobro_id = table.Column<int>(type: "integer", nullable: false),
                    monto_aplicado = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_aplicaciones_cobro_cliente", x => x.id);
                    table.ForeignKey(
                        name: "fk_aplicaciones_cobro_cliente_cobros_cliente_cobro_cliente_id",
                        column: x => x.cobro_cliente_id,
                        principalTable: "cobros_cliente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_aplicaciones_cobro_cliente_documentos_cobro_documento_cobro",
                        column: x => x.documento_cobro_id,
                        principalTable: "documentos_cobro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "programaciones_cobro_detalle",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    programacion_cobro_id = table.Column<int>(type: "integer", nullable: false),
                    documento_cobro_id = table.Column<int>(type: "integer", nullable: false),
                    monto_programado = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programaciones_cobro_detalle", x => x.id);
                    table.ForeignKey(
                        name: "fk_programaciones_cobro_detalle_documentos_cobro_documento_cob",
                        column: x => x.documento_cobro_id,
                        principalTable: "documentos_cobro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_programaciones_cobro_detalle_programaciones_cobro_programac",
                        column: x => x.programacion_cobro_id,
                        principalTable: "programaciones_cobro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ordenes_compra_partidas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    orden_compra_id = table.Column<int>(type: "integer", nullable: false),
                    numero_linea = table.Column<int>(type: "integer", nullable: false),
                    clave_producto = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    cantidad_ordenada = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    cantidad_recibida = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    unidad_medida = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenes_compra_partidas", x => x.id);
                    table.ForeignKey(
                        name: "fk_ordenes_compra_partidas_ordenes_compra_orden_compra_id",
                        column: x => x.orden_compra_id,
                        principalTable: "ordenes_compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recepciones_compra",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    orden_compra_id = table.Column<int>(type: "integer", nullable: false),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_recepcion = table.Column<DateOnly>(type: "date", nullable: false),
                    programa_entrega = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recepciones_compra", x => x.id);
                    table.ForeignKey(
                        name: "fk_recepciones_compra_ordenes_compra_orden_compra_id",
                        column: x => x.orden_compra_id,
                        principalTable: "ordenes_compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "facturas_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organizacion_id = table.Column<int>(type: "integer", nullable: false),
                    proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    orden_compra_id = table.Column<int>(type: "integer", nullable: true),
                    recepcion_compra_id = table.Column<int>(type: "integer", nullable: true),
                    uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    serie = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    folio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_factura = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_vencimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    subtotal = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    iva = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    saldo_pendiente = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tipo_cambio = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    ruta_archivo_pdf = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ruta_archivo_xml = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    estado = table.Column<int>(type: "integer", nullable: false),
                    fecha_tentativa_pago = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_real_pago = table.Column<DateOnly>(type: "date", nullable: true),
                    folio_vale_recepcion_parcial = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_por_id = table.Column<int>(type: "integer", nullable: true),
                    actualizado_por_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_facturas_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_facturas_proveedor_ordenes_compra_orden_compra_id",
                        column: x => x.orden_compra_id,
                        principalTable: "ordenes_compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_facturas_proveedor_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_facturas_proveedor_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_facturas_proveedor_recepciones_compra_recepcion_compra_id",
                        column: x => x.recepcion_compra_id,
                        principalTable: "recepciones_compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "recepciones_compra_partidas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    recepcion_compra_id = table.Column<int>(type: "integer", nullable: false),
                    orden_compra_partida_id = table.Column<int>(type: "integer", nullable: false),
                    cantidad_recibida = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recepciones_compra_partidas", x => x.id);
                    table.ForeignKey(
                        name: "fk_recepciones_compra_partidas_ordenes_compra_partidas_orden_c",
                        column: x => x.orden_compra_partida_id,
                        principalTable: "ordenes_compra_partidas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_recepciones_compra_partidas_recepciones_compra_recepcion_co",
                        column: x => x.recepcion_compra_id,
                        principalTable: "recepciones_compra",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "aplicaciones_pago_proveedor",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pago_proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    factura_proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    monto_aplicado = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_aplicaciones_pago_proveedor", x => x.id);
                    table.ForeignKey(
                        name: "fk_aplicaciones_pago_proveedor_facturas_proveedor_factura_prov",
                        column: x => x.factura_proveedor_id,
                        principalTable: "facturas_proveedor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_aplicaciones_pago_proveedor_pagos_proveedor_pago_proveedor_",
                        column: x => x.pago_proveedor_id,
                        principalTable: "pagos_proveedor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "programaciones_pago_detalle",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    programacion_pago_id = table.Column<int>(type: "integer", nullable: false),
                    factura_proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    monto_programado = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    incluir_en_pago = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programaciones_pago_detalle", x => x.id);
                    table.ForeignKey(
                        name: "fk_programaciones_pago_detalle_facturas_proveedor_factura_prov",
                        column: x => x.factura_proveedor_id,
                        principalTable: "facturas_proveedor",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_programaciones_pago_detalle_programaciones_pago_programacio",
                        column: x => x.programacion_pago_id,
                        principalTable: "programaciones_pago",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_aplicaciones_cobro_cliente_cobro_cliente_id_documento_cobro",
                table: "aplicaciones_cobro_cliente",
                columns: new[] { "cobro_cliente_id", "documento_cobro_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_aplicaciones_cobro_cliente_documento_cobro_id",
                table: "aplicaciones_cobro_cliente",
                column: "documento_cobro_id");

            migrationBuilder.CreateIndex(
                name: "ix_aplicaciones_pago_proveedor_factura_proveedor_id",
                table: "aplicaciones_pago_proveedor",
                column: "factura_proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_aplicaciones_pago_proveedor_pago_proveedor_id_factura_prove",
                table: "aplicaciones_pago_proveedor",
                columns: new[] { "pago_proveedor_id", "factura_proveedor_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_organizacion_id_codigo",
                table: "clientes",
                columns: new[] { "organizacion_id", "codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_organizacion_id_rfc",
                table: "clientes",
                columns: new[] { "organizacion_id", "rfc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cobros_cliente_cliente_id",
                table: "cobros_cliente",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_cobros_cliente_organizacion_id_folio",
                table: "cobros_cliente",
                columns: new[] { "organizacion_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_documentos_cobro_cliente_id",
                table: "documentos_cobro",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_documentos_cobro_organizacion_id_uuid",
                table: "documentos_cobro",
                columns: new[] { "organizacion_id", "uuid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_facturas_proveedor_orden_compra_id",
                table: "facturas_proveedor",
                column: "orden_compra_id");

            migrationBuilder.CreateIndex(
                name: "ix_facturas_proveedor_organizacion_id_uuid",
                table: "facturas_proveedor",
                columns: new[] { "organizacion_id", "uuid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_facturas_proveedor_proveedor_id",
                table: "facturas_proveedor",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_facturas_proveedor_recepcion_compra_id",
                table: "facturas_proveedor",
                column: "recepcion_compra_id");

            migrationBuilder.CreateIndex(
                name: "ix_ordenes_compra_organizacion_id_folio",
                table: "ordenes_compra",
                columns: new[] { "organizacion_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordenes_compra_proveedor_id",
                table: "ordenes_compra",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_ordenes_compra_partidas_orden_compra_id_numero_linea",
                table: "ordenes_compra_partidas",
                columns: new[] { "orden_compra_id", "numero_linea" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pagos_proveedor_organizacion_id_folio",
                table: "pagos_proveedor",
                columns: new[] { "organizacion_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pagos_proveedor_programacion_pago_id",
                table: "pagos_proveedor",
                column: "programacion_pago_id");

            migrationBuilder.CreateIndex(
                name: "ix_pagos_proveedor_proveedor_id",
                table: "pagos_proveedor",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_pagos_recurrentes_organizacion_id",
                table: "pagos_recurrentes",
                column: "organizacion_id");

            migrationBuilder.CreateIndex(
                name: "ix_pagos_recurrentes_proveedor_id",
                table: "pagos_recurrentes",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_cobro_organizacion_id_folio",
                table: "programaciones_cobro",
                columns: new[] { "organizacion_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_cobro_detalle_documento_cobro_id",
                table: "programaciones_cobro_detalle",
                column: "documento_cobro_id");

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_cobro_detalle_programacion_cobro_id_document",
                table: "programaciones_cobro_detalle",
                columns: new[] { "programacion_cobro_id", "documento_cobro_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_pago_organizacion_id_folio",
                table: "programaciones_pago",
                columns: new[] { "organizacion_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_pago_detalle_factura_proveedor_id",
                table: "programaciones_pago_detalle",
                column: "factura_proveedor_id");

            migrationBuilder.CreateIndex(
                name: "ix_programaciones_pago_detalle_programacion_pago_id_factura_pr",
                table: "programaciones_pago_detalle",
                columns: new[] { "programacion_pago_id", "factura_proveedor_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_organizacion_id_codigo",
                table: "proveedores",
                columns: new[] { "organizacion_id", "codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_proveedores_organizacion_id_rfc",
                table: "proveedores",
                columns: new[] { "organizacion_id", "rfc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recepciones_compra_orden_compra_id_folio",
                table: "recepciones_compra",
                columns: new[] { "orden_compra_id", "folio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_recepciones_compra_partidas_orden_compra_partida_id",
                table: "recepciones_compra_partidas",
                column: "orden_compra_partida_id");

            migrationBuilder.CreateIndex(
                name: "ix_recepciones_compra_partidas_recepcion_compra_id_orden_compr",
                table: "recepciones_compra_partidas",
                columns: new[] { "recepcion_compra_id", "orden_compra_partida_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aplicaciones_cobro_cliente");

            migrationBuilder.DropTable(
                name: "aplicaciones_pago_proveedor");

            migrationBuilder.DropTable(
                name: "pagos_recurrentes");

            migrationBuilder.DropTable(
                name: "programaciones_cobro_detalle");

            migrationBuilder.DropTable(
                name: "programaciones_pago_detalle");

            migrationBuilder.DropTable(
                name: "recepciones_compra_partidas");

            migrationBuilder.DropTable(
                name: "cobros_cliente");

            migrationBuilder.DropTable(
                name: "pagos_proveedor");

            migrationBuilder.DropTable(
                name: "documentos_cobro");

            migrationBuilder.DropTable(
                name: "programaciones_cobro");

            migrationBuilder.DropTable(
                name: "facturas_proveedor");

            migrationBuilder.DropTable(
                name: "ordenes_compra_partidas");

            migrationBuilder.DropTable(
                name: "programaciones_pago");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "recepciones_compra");

            migrationBuilder.DropTable(
                name: "ordenes_compra");

            migrationBuilder.DropTable(
                name: "proveedores");
        }
    }
}
