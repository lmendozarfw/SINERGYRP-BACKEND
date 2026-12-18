using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Enumeraciones;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Excepciones;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Facturas;

public sealed record CrearFacturaSolicitud(
    IReadOnlyCollection<RegistrarPartidaFacturaDto> Partidas,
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
    string? Observaciones = null
);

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
    IUsoCfdiSatRepositorio usosCfdiSat,
    IRepositorio<ImpuestoSat> impuestosSat,
    IRepositorio<TipoFactorSat> tiposFactorSat,
    IRepositorio<TasaCuotaSat> tasasCuotasSat,
    IDocumentoRepositorio documentos,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearFacturaComando, Resultado<int>>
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

        var tipoCambioReciente = await tiposCambio.ObtenerUltimoPorMonedasAsync(tipoCambio.IdMonedaOrigen, tipoCambio.IdMonedaDestino, cancellationToken);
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
            datos.FechaVencimiento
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

        if (datos.Partidas is null || datos.Partidas.Count == 0)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La factura debe contener al menos una partida.");
        }

        try
        {
            foreach (var partidaDto in datos.Partidas)
            {
                var partida = factura.AgregarPartida(
                    partidaDto.Concepto,
                    partidaDto.Cantidad,
                    partidaDto.PrecioUnitario,
                    partidaDto.TipoDescuento,
                    partidaDto.Descuento,
                    partidaDto.IdProductoServicioSat,
                    partidaDto.IdUnidadMedidaSat);

                var impuestosDto = partidaDto.Impuestos ?? Array.Empty<PartidaImpuestosDto>();
                if (partidaDto.ObjetoAImpuesto != ObjetoImpuesto.NoObjeto && impuestosDto.Count == 0)
                {
                    return Resultado<int>.Falla(ErrorOperacion.Validacion, $"La partida {partidaDto.NumeroPartida} requiere impuestos según el objeto de impuesto.");
                }
                if (partidaDto.ObjetoAImpuesto == ObjetoImpuesto.NoObjeto && impuestosDto.Count > 0)
                {
                    return Resultado<int>.Falla(ErrorOperacion.Validacion, $"La partida {partidaDto.NumeroPartida} es no objeto de impuesto y no debe registrar impuestos.");
                }

                foreach (var impuestoDto in impuestosDto)
                {
                    var resultadoImpuesto = await ValidarYObtenerImpuestoAsync(impuestoDto, partida.CalcularBaseGravable(), cancellationToken);
                    if (resultadoImpuesto.Error is ErrorOperacion errorImpuesto)
                    {
                        return Resultado<int>.Falla(errorImpuesto, resultadoImpuesto.Detalle ?? "Error al validar el impuesto.");
                    }

                    var impuesto = resultadoImpuesto.Datos!;
                    partida.AgregarImpuesto(
                        impuesto.IdImpuestoSat,
                        impuesto.IdTipoFactor,
                        impuesto.IdTasaCuota,
                        impuesto.EsRetencion,
                        impuesto.TasaOCuota,
                        impuesto.TipoFactorCodigo);
                }
            }

            factura.RecalcularTotales(ObtenerFactorMonedaBase(tipoCambio, datos.IdMoneda));
            ValidarImportesCalculados(factura, datos);

            await documentos.AgregarAsync(factura, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Resultado<int>.Ok(factura.Id);
        }
        catch (ExcepcionDominio ex)
        {
            return Resultado<int>.Falla(ex.Tipo == TipoErrorDominio.ReglaNegocio ? ErrorOperacion.EstadoInvalido : ErrorOperacion.Validacion, ex.Message);
        }
    }

    private async Task<Resultado<DatosImpuesto>> ValidarYObtenerImpuestoAsync(
        PartidaImpuestosDto impuestoDto,
        decimal basePartida,
        CancellationToken cancellationToken)
    {
        var impuestoSat = await impuestosSat.ObtenerPorIdAsync(impuestoDto.IdImpuestoSat, cancellationToken);
        if (impuestoSat is null || !impuestoSat.Activo)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.NoEncontrado, "Impuesto SAT no encontrado o inactivo.");
        }

        var tipoFactor = await tiposFactorSat.ObtenerPorIdAsync(impuestoDto.IdTipoFactorSat, cancellationToken);
        if (tipoFactor is null || !tipoFactor.Activo)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.NoEncontrado, "Tipo de factor SAT no encontrado o inactivo.");
        }

        var tasaCuota = await tasasCuotasSat.ObtenerPorIdAsync(impuestoDto.IdTasaCuotaSat, cancellationToken);
        if (tasaCuota is null || !tasaCuota.Activo)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.NoEncontrado, "Tasa o cuota SAT no encontrada o inactiva.");
        }

        if (tasaCuota.ImpuestoSatId != impuestoDto.IdImpuestoSat || tasaCuota.TipoFactorSatId != impuestoDto.IdTipoFactorSat)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.Validacion, "La tasa o cuota no corresponde al impuesto y tipo de factor seleccionados.");
        }

        var esRetencion = tasaCuota.AplicaRetencion && !tasaCuota.AplicaTraslado;
        if (!tasaCuota.AplicaRetencion && !tasaCuota.AplicaTraslado)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.Validacion, "La tasa o cuota no aplica para traslado ni retención.");
        }

        var tipoFactorCodigo = tipoFactor.Codigo.ToUpperInvariant();
        var tasaOCuota = tipoFactorCodigo switch
        {
            "TASA" => tasaCuota.ValorMaximo ?? tasaCuota.ValorMinimo ?? 0m,
            "CUOTA" => tasaCuota.ValorMaximo ?? tasaCuota.ValorMinimo ?? 0m,
            "EXENTO" => 0m,
            _ => throw new ExcepcionDominio($"El tipo de factor '{tipoFactor.Codigo}' no es soportado.", TipoErrorDominio.Validacion)
        };

        if (tipoFactorCodigo is "TASA" or "CUOTA" && tasaOCuota <= 0)
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.Validacion, "La tasa o cuota del impuesto debe ser mayor a cero.");
        }

        var importeCalculado = decimal.Round(
            tipoFactorCodigo == "TASA" ? basePartida * tasaOCuota : tipoFactorCodigo == "CUOTA" ? tasaOCuota : 0m,
            6,
            MidpointRounding.AwayFromZero);
        if (importeCalculado != decimal.Round(impuestoDto.Importe, 6, MidpointRounding.AwayFromZero))
        {
            return Resultado<DatosImpuesto>.Falla(ErrorOperacion.Validacion, "El importe del impuesto no coincide con el cálculo de la tasa o cuota.");
        }

        return Resultado<DatosImpuesto>.Ok(new DatosImpuesto(
            impuestoDto.IdImpuestoSat,
            impuestoDto.IdTipoFactorSat,
            impuestoDto.IdTasaCuotaSat,
            esRetencion,
            tasaOCuota,
            tipoFactor.Codigo));
    }

    private static decimal ObtenerFactorMonedaBase(TipoCambio tipoCambio, int idMoneda)
    {
        if (tipoCambio.IdMonedaOrigen == idMoneda)
        {
            return tipoCambio.Valor;
        }
        if (tipoCambio.IdMonedaDestino == idMoneda && tipoCambio.Valor != 0)
        {
            return 1m / tipoCambio.Valor;
        }

        throw new ExcepcionDominio("El tipo de cambio no permite convertir a la moneda base.", TipoErrorDominio.Validacion, nameof(idMoneda));
    }

    private static void ValidarImportesCalculados(DocumentoCxc factura, CrearFacturaSolicitud datos)
    {
        if (factura.Subtotal != decimal.Round(datos.Subtotal, 6, MidpointRounding.AwayFromZero))
        {
            throw new ExcepcionDominio("El subtotal enviado no coincide con el calculado a partir de las partidas.", TipoErrorDominio.Validacion, nameof(datos.Subtotal));
        }
        if (factura.Descuento != decimal.Round(datos.Descuento, 6, MidpointRounding.AwayFromZero))
        {
            throw new ExcepcionDominio("El descuento enviado no coincide con el calculado a partir de las partidas.", TipoErrorDominio.Validacion, nameof(datos.Descuento));
        }
        if (factura.ImpuestosTrasladados != decimal.Round(datos.ImpuestosTrasladados, 6, MidpointRounding.AwayFromZero))
        {
            throw new ExcepcionDominio("Los impuestos trasladados enviados no coinciden con los calculados.", TipoErrorDominio.Validacion, nameof(datos.ImpuestosTrasladados));
        }
        if (factura.ImpuestosRetenidos != decimal.Round(datos.ImpuestosRetenidos, 6, MidpointRounding.AwayFromZero))
        {
            throw new ExcepcionDominio("Los impuestos retenidos enviados no coinciden con los calculados.", TipoErrorDominio.Validacion, nameof(datos.ImpuestosRetenidos));
        }
        if (datos.TotalMonedaBase.HasValue && factura.TotalMonedaBase != decimal.Round(datos.TotalMonedaBase.Value, 6, MidpointRounding.AwayFromZero))
        {
            throw new ExcepcionDominio("El total en moneda base enviado no coincide con el calculado.", TipoErrorDominio.Validacion, nameof(datos.TotalMonedaBase));
        }
    }

    private sealed record DatosImpuesto(
        int IdImpuestoSat,
        int IdTipoFactor,
        int IdTasaCuota,
        bool EsRetencion,
        decimal TasaOCuota,
        string TipoFactorCodigo);
}
