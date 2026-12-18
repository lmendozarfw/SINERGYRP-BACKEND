using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDocumentoCxcPartidaProductoPunto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "documentos_cxc_partida_producto_puntos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_unidad_negocio = table.Column<int>(type: "integer", nullable: false),
                    id_documento_cxc_partida = table.Column<int>(type: "integer", nullable: false),
                    id_articulo = table.Column<int>(type: "integer", nullable: false),
                    punto = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documentos_cxc_partida_producto_puntos", x => x.id);
                    table.ForeignKey(
                        name: "fk_documentos_cxc_partida_producto_puntos_unidades_negocio_id_",
                        column: x => x.id_unidad_negocio,
                        principalTable: "unidades_negocio",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_documentos_cxc_partida_producto_puntos_id_documento_cxc_par",
                table: "documentos_cxc_partida_producto_puntos",
                column: "id_documento_cxc_partida");

            migrationBuilder.CreateIndex(
                name: "ix_documentos_cxc_partida_producto_puntos_id_documento_cxc_par1",
                table: "documentos_cxc_partida_producto_puntos",
                columns: new[] { "id_documento_cxc_partida", "id_articulo", "punto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_documentos_cxc_partida_producto_puntos_id_unidad_negocio",
                table: "documentos_cxc_partida_producto_puntos",
                column: "id_unidad_negocio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "documentos_cxc_partida_producto_puntos");
        }
    }
}
