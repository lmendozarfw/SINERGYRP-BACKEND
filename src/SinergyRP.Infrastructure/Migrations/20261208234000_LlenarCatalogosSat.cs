using System.Reflection;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SinergyRP.Infrastructure.Persistencia;

#nullable disable

namespace SinergyRP.Infrastructure.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261208234000_LlenarCatalogosSat")]
    public class LlenarCatalogosSat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(
                "SinergyRP.Infrastructure.Persistencia.Semillas.catalogos_sat.sql");
            if (stream is null)
                throw new InvalidOperationException("No se encontró la semilla de catálogos SAT.");

            using var lector = new StreamReader(stream);
            migrationBuilder.Sql(lector.ReadToEnd());
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
