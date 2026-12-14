using Microsoft.AspNetCore.Mvc;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.Contactos;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.CuentasBancarias;
using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.Domicilios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Api.Controladores;

[Route("api/clientes")]
public sealed class ClientesControlador(IMediador mediador) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearClienteSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new CrearClienteComando(
            ctx,
            solicitud.Codigo,
            solicitud.RazonSocial,
            solicitud.TipoPersona,
            solicitud.Rfc,
            solicitud.NombreComercial,
            solicitud.IdentificadorFiscalExtranjero,
            solicitud.ClasificacionClienteId
        ), ct));
    }

    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int registros = 20,
        CancellationToken ct = default)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Ok(await mediador.Enviar(
            new ListarClientesConsulta(ctx, new PaginacionDto(pagina, registros)),
            ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ObtenerClienteDetalleConsulta(ctx, id), ct));
    }

    [HttpPut("{id:int}/informacion-general")]
    public async Task<IActionResult> ActualizarInformacionGeneral(
        int id,
        ActualizarInformacionGeneralSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarInformacionGeneralComando(
            ctx,
            id,
            solicitud.Codigo,
            solicitud.RazonSocial,
            solicitud.TipoPersona,
            solicitud.Rfc,
            solicitud.NombreComercial,
            solicitud.IdentificadorFiscalExtranjero,
            solicitud.ClasificacionClienteId
        ), ct));
    }

    [HttpPut("{id:int}/informacion-fiscal")]
    public async Task<IActionResult> ActualizarInformacionFiscal(
        int id,
        ActualizarInformacionFiscalSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarInformacionFiscalComando(
            ctx,
            id,
            solicitud.RegimenFiscalId,
            solicitud.TipoIvaId,
            solicitud.CuentaContable,
            solicitud.UsoCfdiPredeterminadoId
        ), ct));
    }

    [HttpPut("{id:int}/credito")]
    public async Task<IActionResult> ActualizarInformacionCredito(
        int id,
        ActualizarInformacionCreditoSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarInformacionCreditoComando(
            ctx,
            id,
            solicitud.FormaPagoPredeterminadaId,
            solicitud.MetodoPagoPredeterminadoId,
            solicitud.LimiteCredito,
            solicitud.DiasCredito,
            solicitud.Observaciones
        ), ct));
    }

    [HttpPost("{id:int}/domicilios")]
    public async Task<IActionResult> AgregarDomicilio(int id, DomicilioSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AgregarDomicilioComando(
            ctx,
            id,
            solicitud.TipoDomicilio,
            solicitud.Calle,
            solicitud.NumeroExterior,
            solicitud.PaisId,
            solicitud.EstadoId,
            solicitud.MunicipioId,
            solicitud.Colonia,
            solicitud.CodigoPostal,
            solicitud.Alias,
            solicitud.NombreReceptor,
            solicitud.NumeroInterior,
            solicitud.Telefono,
            solicitud.Referencias,
            solicitud.EsPrincipal
        ), ct));
    }

    [HttpPut("{id:int}/domicilios/{domicilioId:int}")]
    public async Task<IActionResult> ActualizarDomicilio(
        int id,
        int domicilioId,
        DomicilioSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarDomicilioComando(
            ctx,
            id,
            domicilioId,
            solicitud.TipoDomicilio,
            solicitud.Calle,
            solicitud.NumeroExterior,
            solicitud.PaisId,
            solicitud.EstadoId,
            solicitud.MunicipioId,
            solicitud.Colonia,
            solicitud.CodigoPostal,
            solicitud.Alias,
            solicitud.NombreReceptor,
            solicitud.NumeroInterior,
            solicitud.Telefono,
            solicitud.Referencias,
            solicitud.EsPrincipal
        ), ct));
    }

    [HttpDelete("{id:int}/domicilios/{domicilioId:int}")]
    public async Task<IActionResult> EliminarDomicilio(int id, int domicilioId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new EliminarDomicilioComando(ctx, id, domicilioId), ct);
        return resultado.Exito ? NoContent() : Problema(resultado.Error!.Value, resultado.Detalle);
    }

    [HttpPost("{id:int}/contactos")]
    public async Task<IActionResult> AgregarContacto(int id, ContactoSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AgregarContactoComando(
            ctx,
            id,
            solicitud.Nombre,
            solicitud.Puesto,
            solicitud.TipoContacto,
            solicitud.Telefono,
            solicitud.Email,
            solicitud.EsPrincipal
        ), ct));
    }

    [HttpPut("{id:int}/contactos/{contactoId:int}")]
    public async Task<IActionResult> ActualizarContacto(
        int id,
        int contactoId,
        ContactoSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarContactoComando(
            ctx,
            id,
            contactoId,
            solicitud.Nombre,
            solicitud.Puesto,
            solicitud.TipoContacto,
            solicitud.Telefono,
            solicitud.Email,
            solicitud.EsPrincipal
        ), ct));
    }

    [HttpDelete("{id:int}/contactos/{contactoId:int}")]
    public async Task<IActionResult> EliminarContacto(int id, int contactoId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new EliminarContactoComando(ctx, id, contactoId), ct);
        return resultado.Exito ? NoContent() : Problema(resultado.Error!.Value, resultado.Detalle);
    }

    [HttpPost("{id:int}/cuentas-bancarias")]
    public async Task<IActionResult> AgregarCuentaBancaria(int id, CuentaBancariaSolicitud solicitud, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new AgregarCuentaBancariaComando(
            ctx,
            id,
            solicitud.Banco,
            solicitud.MonedaId,
            solicitud.TitularCuenta,
            solicitud.NombreCuenta,
            solicitud.NumeroCuenta,
            solicitud.Clabe,
            solicitud.Observaciones
        ), ct));
    }

    [HttpPut("{id:int}/cuentas-bancarias/{cuentaBancariaId:int}")]
    public async Task<IActionResult> ActualizarCuentaBancaria(
        int id,
        int cuentaBancariaId,
        CuentaBancariaSolicitud solicitud,
        CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        return Responder(await mediador.Enviar(new ActualizarCuentaBancariaComando(
            ctx,
            id,
            cuentaBancariaId,
            solicitud.Banco,
            solicitud.MonedaId,
            solicitud.TitularCuenta,
            solicitud.NombreCuenta,
            solicitud.NumeroCuenta,
            solicitud.Clabe,
            solicitud.Observaciones
        ), ct));
    }

    [HttpDelete("{id:int}/cuentas-bancarias/{cuentaBancariaId:int}")]
    public async Task<IActionResult> EliminarCuentaBancaria(int id, int cuentaBancariaId, CancellationToken ct)
    {
        if (!TryContexto(out var ctx)) return Unauthorized();
        var resultado = await mediador.Enviar(new EliminarCuentaBancariaComando(ctx, id, cuentaBancariaId), ct);
        return resultado.Exito ? NoContent() : Problema(resultado.Error!.Value, resultado.Detalle);
    }
}
