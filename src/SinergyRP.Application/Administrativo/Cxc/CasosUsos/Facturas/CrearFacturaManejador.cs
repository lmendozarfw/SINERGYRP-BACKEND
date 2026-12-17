using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Facturas;

public sealed record CrearFacturaSolicitud(
    int IdUnidadNegocio,
    int IdEmisorFiscal,
    int IdCliente,
    int IdConceptoMovimiento,
    string Serie,
    string Folio,
    DateOnly FechaDocumento,
    DateOnly FechaVencimiento,
    int IdMoneda,
    int IdTipoCambio,
    decimal Subtotal,
    decimal Descuento,
    decimal ImpuestosTrasladados,
    decimal ImpuestosRetenidos,
    decimal? TotalMonedaBase,
    int IdFormaPagoSat,
    int IdMetodoPagoSat,
    int IdUsoCfdiSat,
    string Exportacion,
    string LugarExpedicion,
    string? Origen = null,
    string? Observaciones = null);

public sealed record CrearFacturaComando(
    ContextoOperacion Contexto,
    CrearFacturaSolicitud Solicitud) : ISolicitud<Resultado<int>>;

public sealed class CrearFacturaComandoManejador(
    IClienteRepositorio clientes,
    IConceptoMovimientoCxcRepositorio conceptos,
    IUnidadNegocioRepositorio unidadesNegocio,
    IEmisorFiscalRepositorio emisoresFiscales,
    IMonedaRepositorio monedas,
    ITipoCambioRepositorio tiposCambio,
    IFormaPagoSatRepositorio formasPagoSat,
    IMetodoPagoSatRepositorio metodosPagoSat,
    ISerieFolioRepositorio serieFolio,
    IUsoCfdiSatRepositorio usosCfdiSat) : IManejadorSolicitud<CrearFacturaComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearFacturaComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;

        var unidadNegocio = await unidadesNegocio.ObtenerPorIdAsync(datos.IdUnidadNegocio, ctx.OrganizacionId, cancellationToken);
        if (unidadNegocio is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Unidad de negocio no encontrada.");
        }
        if (!unidadNegocio.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La unidad de negocio no está activa.");
        }

        var emisorFiscal = await emisoresFiscales.ObtenerPorIdAsync(datos.IdEmisorFiscal, ctx.OrganizacionId, cancellationToken);
        if (emisorFiscal is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.");
        }
        if (!emisorFiscal.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El emisor fiscal no está activo.");
        }

        var cliente = await clientes.ObtenerPorIdAsync(datos.IdCliente, ctx.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }
        if (!cliente.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El cliente no está activo.");
        }

        var concepto = await conceptos.ObtenerPorIdAsync(datos.IdConceptoMovimiento, ctx.OrganizacionId, cancellationToken);
        if (concepto is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Concepto de movimiento no encontrado.");
        }
        if (!concepto.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El concepto de movimiento no está activo.");
        }
        if (concepto.Tipo != (int)TipoConceptoMovimientoCxc.FacturaVenta)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El concepto de movimiento no corresponde a una factura de venta.");
        }

        var moneda = await monedas.ObtenerPorIdAsync(datos.IdMoneda, cancellationToken);
        if (moneda is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");
        }
        if (!moneda.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La moneda no está activa.");
        }

        var tipoCambio = await tiposCambio.ObtenerPorIdAsync(datos.IdTipoCambio, cancellationToken);
        if (tipoCambio is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Tipo de cambio no encontrado.");
        }
        if (tipoCambio.IdMonedaOrigen != datos.IdMoneda && tipoCambio.IdMonedaDestino != datos.IdMoneda)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El tipo de cambio no corresponde a la moneda seleccionada.");
        }

        var tipoCambioReciente = await tiposCambio.ObtenerUltimoPorMonedasAsync(
            tipoCambio.IdMonedaOrigen,
            tipoCambio.IdMonedaDestino,
            cancellationToken);
        if (tipoCambioReciente is null || tipoCambioReciente.Id != tipoCambio.Id)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El tipo de cambio debe ser el último registrado para la moneda seleccionada.");
        }

        var formaPagoSat = await formasPagoSat.ObtenerPorIdAsync(datos.IdFormaPagoSat, cancellationToken);
        if (formaPagoSat is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Forma de pago SAT no encontrada.");
        }
        if (!formaPagoSat.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La forma de pago SAT no está activa.");
        }

        var metodoPagoSat = await metodosPagoSat.ObtenerPorIdAsync(datos.IdMetodoPagoSat, cancellationToken);
        if (metodoPagoSat is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Método de pago SAT no encontrado.");
        }
        if (!metodoPagoSat.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El método de pago SAT no está activo.");
        }

        var usoCfdiSat = await usosCfdiSat.ObtenerPorIdAsync(datos.IdUsoCfdiSat, cancellationToken);
        if (usoCfdiSat is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Uso CFDI no encontrado.");
        }
        if (!usoCfdiSat.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "El uso CFDI no está activo.");
        }
        var factura = DocumentoCxc.NuevaFactura(
            ctx.OrganizacionId,
            datos.IdUnidadNegocio,
            datos.IdEmisorFiscal,
            datos.IdCliente,
            datos.IdConceptoMovimiento,
            ctx.UsuarioId
        );
        // Generación del siguiente folio
        var serie = await serieFolio.ObtenerPorTipoDocumento(TipoDocumento.Factura);
        if (serie is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Serie no encontrada.");
        }
        if (!serie.Activo)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La serie no está activa.");
        }
        factura.DefinirIdentificacion(
            serie.Serie,
            serie.ObtenerFolio().ToString(),
            datos.FechaDocumento,
            datos.FechaDocumento
        );
        factura.DefinirMoneda(
            datos.IdMoneda,
            datos.IdTipoCambio
        );
        factura.DefinirOrigen(
            datos.Origen,
            datos.Observaciones
        );
        factura.DefinirDatosFiscales(
            datos.IdFormaPagoSat,
            datos.IdMetodoPagoSat,
            datos.IdUsoCfdiSat,
            datos.Exportacion,
            datos.LugarExpedicion
        );
        // factura.DefinirImportes(
            
        // );
        throw new NotImplementedException();
    }
}
