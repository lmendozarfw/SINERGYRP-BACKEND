using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo;

namespace SinergyRP.Api.Controladores;

[ApiController]
public abstract class ControladorApi : ControllerBase
{
    /// <summary>Construye el contexto de la operación o responde false si el token no trae los claims requeridos.</summary>
    protected bool TryContexto(out ContextoOperacion contexto)
    {
        contexto = null!;
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var usuarioId))
            return false;
        if (!int.TryParse(User.FindFirst("organizacionId")?.Value, out var organizacionId))
            return false;
        if (!Guid.TryParse(User.FindFirst("sesionId")?.Value, out var sesionId))
            return false;
        var roles = User.FindAll("role").Select(c => c.Value).ToList();
        contexto = new ContextoOperacion(usuarioId, organizacionId, sesionId, roles);
        return true;
    }

    protected IActionResult Responder<T>(ResultadoOperacion<T> resultado) =>
        resultado.Exito ? Ok(resultado.Datos) : Problema(resultado.Error!.Value, resultado.Detalle);

    protected IActionResult Problema(ErrorOperacion error, string? detalle) => error switch
    {
        ErrorOperacion.NoEncontrado => Problem(title: detalle, statusCode: StatusCodes.Status404NotFound),
        ErrorOperacion.Duplicado => Problem(title: detalle, statusCode: StatusCodes.Status409Conflict),
        ErrorOperacion.EstadoInvalido => Problem(title: detalle, statusCode: StatusCodes.Status409Conflict),
        ErrorOperacion.NoAutorizado => Problem(title: detalle, statusCode: StatusCodes.Status403Forbidden),
        _ => Problem(title: detalle, statusCode: StatusCodes.Status400BadRequest)
    };
}
