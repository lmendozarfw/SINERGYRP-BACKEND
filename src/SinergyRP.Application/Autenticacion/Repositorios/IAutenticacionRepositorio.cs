
using SinergyRP.Application.Autenticacion.Dtos;

namespace SinergyRP.Application.Autenticacion.Repositorios;

public interface IAutenticacionRepositorio
{
    public Task<RespuestaInicioSesionDto> InicioSesion(string codigo, string contrasena, string codigoOrganizacion);
    public Task<RespuestaYoDto> Yo();
    public Task<RespuestaInicioSesionDto> RenovarTokenAcceso(string tokenRenovacion);
}