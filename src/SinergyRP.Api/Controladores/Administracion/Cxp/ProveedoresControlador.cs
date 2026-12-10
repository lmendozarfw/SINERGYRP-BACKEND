using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

/// <summary>Catalogo de proveedores de la organizacion del token, con contactos, domicilios, cuentas y unidades de negocio.</summary>
[Route("api/cxp/proveedores")]
public sealed class ProveedoresControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearProveedorComando(ctx, solicitud), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarProveedoresConsulta(ctx), ct));
    }

    [HttpGet("selector")]
    public async Task<IActionResult> Selector(CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(new ListarProveedoresSelectorConsulta(ctx), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerProveedorConsulta(ctx, id), ct));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarProveedorComando(ctx, id, solicitud), ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarProveedorComando(ctx, id), ct));
    }

    /// <summary>Activa o desactiva el contrarrecibo que bloquea el pago.</summary>
    [HttpPut("{id:int}/contrarrecibo")]
    public async Task<IActionResult> Contrarrecibo(int id, DefinirContrarreciboSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new DefinirContrarreciboComando(ctx, id, solicitud.RequiereContrarrecibo), ct));
    }

    [HttpPost("{id:int}/contactos")]
    public async Task<IActionResult> CrearContacto(int id, ContactoProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearContactoProveedorComando(ctx, id, solicitud), ct));
    }

    [HttpPut("{id:int}/contactos/{contactoId:int}")]
    public async Task<IActionResult> ActualizarContacto(int id, int contactoId, ActualizarContactoProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarContactoProveedorComando(ctx, id, contactoId, solicitud), ct));
    }

    [HttpDelete("{id:int}/contactos/{contactoId:int}")]
    public async Task<IActionResult> EliminarContacto(int id, int contactoId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarContactoProveedorComando(ctx, id, contactoId), ct));
    }

    [HttpPost("{id:int}/domicilios")]
    public async Task<IActionResult> CrearDomicilio(int id, DomicilioProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearDomicilioProveedorComando(ctx, id, solicitud), ct));
    }

    [HttpPut("{id:int}/domicilios/{domicilioId:int}")]
    public async Task<IActionResult> ActualizarDomicilio(int id, int domicilioId, ActualizarDomicilioProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarDomicilioProveedorComando(ctx, id, domicilioId, solicitud), ct));
    }

    [HttpDelete("{id:int}/domicilios/{domicilioId:int}")]
    public async Task<IActionResult> EliminarDomicilio(int id, int domicilioId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarDomicilioProveedorComando(ctx, id, domicilioId), ct));
    }

    [HttpPost("{id:int}/cuentas-bancarias")]
    public async Task<IActionResult> CrearCuenta(int id, CuentaBancariaProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearCuentaBancariaProveedorComando(ctx, id, solicitud), ct));
    }

    [HttpPut("{id:int}/cuentas-bancarias/{cuentaId:int}")]
    public async Task<IActionResult> ActualizarCuenta(int id, int cuentaId, ActualizarCuentaBancariaProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarCuentaBancariaProveedorComando(ctx, id, cuentaId, solicitud), ct));
    }

    [HttpDelete("{id:int}/cuentas-bancarias/{cuentaId:int}")]
    public async Task<IActionResult> EliminarCuenta(int id, int cuentaId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarCuentaBancariaProveedorComando(ctx, id, cuentaId), ct));
    }

    [HttpPost("{id:int}/unidades-negocio")]
    public async Task<IActionResult> CrearUnidad(int id, ProveedorUnidadNegocioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearUnidadNegocioProveedorComando(ctx, id, solicitud), ct));
    }

    [HttpPut("{id:int}/unidades-negocio/{vinculoId:int}")]
    public async Task<IActionResult> ActualizarUnidad(int id, int vinculoId, ActualizarUnidadNegocioProveedorSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarUnidadNegocioProveedorComando(ctx, id, vinculoId, solicitud), ct));
    }

    [HttpDelete("{id:int}/unidades-negocio/{vinculoId:int}")]
    public async Task<IActionResult> EliminarUnidad(int id, int vinculoId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new EliminarUnidadNegocioProveedorComando(ctx, id, vinculoId), ct));
    }
}
