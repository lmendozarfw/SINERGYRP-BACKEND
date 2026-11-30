using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestriccionAcceso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "restriccion_acceso",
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
                    table.PrimaryKey("pk_restriccion_acceso", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "restricciones_acceso_excepciones",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    restriccion_acceso_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restricciones_acceso_excepciones", x => x.id);
                    table.ForeignKey(
                        name: "fk_restricciones_acceso_excepciones_restriccion_acceso_restric",
                        column: x => x.restriccion_acceso_id,
                        principalTable: "restriccion_acceso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_restricciones_acceso_excepciones_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "restricciones_acceso_usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    restriccion_acceso_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restricciones_acceso_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "fk_restricciones_acceso_usuarios_restriccion_acceso_restriccio",
                        column: x => x.restriccion_acceso_id,
                        principalTable: "restriccion_acceso",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_restricciones_acceso_usuarios_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_restricciones_acceso_excepciones_restriccion_acceso_id_usua",
                table: "restricciones_acceso_excepciones",
                columns: new[] { "restriccion_acceso_id", "usuario_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_restricciones_acceso_excepciones_usuario_id",
                table: "restricciones_acceso_excepciones",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_restricciones_acceso_usuarios_restriccion_acceso_id_usuario",
                table: "restricciones_acceso_usuarios",
                columns: new[] { "restriccion_acceso_id", "usuario_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_restricciones_acceso_usuarios_usuario_id",
                table: "restricciones_acceso_usuarios",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "restricciones_acceso_excepciones");

            migrationBuilder.DropTable(
                name: "restricciones_acceso_usuarios");

            migrationBuilder.DropTable(
                name: "restriccion_acceso");
        }
    }
}
