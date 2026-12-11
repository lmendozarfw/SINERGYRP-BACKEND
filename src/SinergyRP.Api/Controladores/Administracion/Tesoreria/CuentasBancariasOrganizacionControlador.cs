using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.CuentasBancarias;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores.Administracion.Tesoreria;

/// <summary>Cuentas bancarias propias de la organizacion, usadas para confirmar la dispersion.</summary>
[Route("api/tesoreria/cuentas-bancarias")]
public sealed class CuentasBancariasOrganizacionControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarCuentasBancariasOrganizacionConsulta(ctx), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> Selector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarCuentasBancariasOrganizacionSelectorConsulta(ctx), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerCuentaBancariaOrganizacionConsulta(ctx, id), ct));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CuentaBancariaOrganizacionSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearCuentaBancariaOrganizacionComando(ctx, solicitud), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, CuentaBancariaOrganizacionSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarCuentaBancariaOrganizacionComando(ctx, id, solicitud), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarCuentaBancariaOrganizacionComando(ctx, id), ct));
    }
}
