using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Sesiones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sesiones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    id_usuario = table.Column<int>(type: "integer", nullable: false),
                    id_organizacion = table.Column<int>(type: "integer", nullable: false),
                    token_renovacion_hash = table.Column<string>(type: "text", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_expiracion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_revocacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_ultima_actividad = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    direccion_ip = table.Column<string>(type: "text", nullable: true),
                    nombre_dispositivo = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sesiones", x => x.id);
                    table.ForeignKey(
                        name: "fk_sesiones_organizaciones_id_organizacion",
                        column: x => x.id_organizacion,
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_sesiones_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_sesiones_id_organizacion",
                table: "sesiones",
                column: "id_organizacion");

            migrationBuilder.CreateIndex(
                name: "ix_sesiones_id_usuario",
                table: "sesiones",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "ix_sesiones_token_renovacion_hash",
                table: "sesiones",
                column: "token_renovacion_hash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sesiones");
        }
    }
}
