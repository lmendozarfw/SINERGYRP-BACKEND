using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Autorizacion.CasosUso.Organizacion;
using SinergyRP.Application.Mediador;

[ApiController]
[Route("api/organizaciones")]
public class OrganizacionesControlador(IMediador mediador) : ControllerBase
{
    [HttpGet("selector")]
    public async Task<IActionResult> ListarOrganizacionesSelector(CancellationToken ct)
    {
        return Responder(await mediador.Enviar(new ListarOrganizacionesSelectorSolicitud(), ct));
    }

    // @todo luego quitar este codigo duplicado y usarlo desde otra parte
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