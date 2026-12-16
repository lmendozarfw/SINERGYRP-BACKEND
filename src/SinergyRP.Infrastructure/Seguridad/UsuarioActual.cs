using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SinergyRP.Application.Decoradores.Seguridad;

public class UsuarioActual(
    IHttpContextAccessor _httpContextAccessor
) : IUsuarioActual
{

    private ClaimsPrincipal Usuario =>
        _httpContextAccessor.HttpContext?.User
        ?? throw new UnauthorizedAccessException(
            "No se pudo obtener el usuario actual.");

    public int IdUsuario => 
    int.Parse(Usuario.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("El usuario no tiene un identificador válido."));

    public int IdOrganizacion =>
        int.Parse(Usuario.FindFirstValue("organizacionId")
            ?? throw new UnauthorizedAccessException(
                "No se pudo identificar la organización activa."));
    
    public Guid IdSesion => Guid.Parse(Usuario.FindFirstValue("sesionId") ?? 
        throw new UnauthorizedAccessException("No se pudo identificar ls sesión activa."));
}