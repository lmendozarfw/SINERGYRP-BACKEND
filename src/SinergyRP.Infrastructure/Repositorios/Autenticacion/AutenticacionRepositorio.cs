using SinergyRP.Application.Autenticacion.Dtos;
using SinergyRP.Application.Autenticacion.Repositorios;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios.Autenticacion;

public sealed class AutenticacionRepositorio(ApplicationDbContext context) : IAutenticacionRepositorio
{
    public Task<RespuestaInicioSesionDto> InicioSesion(string codigo, string contrasena, string codigoOrganizacion)
    {
        throw new NotImplementedException();
    }

    public Task<RespuestaInicioSesionDto> RenovarTokenAcceso(string tokenRenovacion)
    {
        throw new NotImplementedException();
    }

    public Task<RespuestaYoDto> Yo()
    {
        throw new NotImplementedException();
    }
}
