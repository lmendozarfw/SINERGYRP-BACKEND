using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SinergyRP.Application.Administrativo.Tesoreria.Dtos;
using SinergyRP.Application.Administrativo.Tesoreria.Servicios;

namespace SinergyRP.Infrastructure.Servicios.Banxico;

public sealed class BanxicoServicio
(
    HttpClient httpClient,
    IOptions<OpcionesBanxico> opciones
) : IBanxicoServicio
{
    async Task<BanxicoTipoCambioDto> IBanxicoServicio.ObtenerTipoCambioActual(CancellationToken ct)
    {
        var configuracion = opciones.Value;
        var url = $"{configuracion.UrlBase}/{configuracion.SerieTipoCambioFix}/datos/oportuno";
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
        solicitud.Headers.Add("Bmx-Token", configuracion.TokenSeries);
        using var respuesta = await httpClient.SendAsync(solicitud, ct);

        respuesta.EnsureSuccessStatusCode();

        var resultado = await respuesta.Content.ReadFromJsonAsync<BanxicoBmxRespuesta>();
        if (resultado is null)
        {
            throw new InvalidOperationException("Banxico no devolvió observaciones del tipo de cambio.");
        }
        var observacion = resultado.Bmx;
        if (observacion is null)
        {
            throw new InvalidOperationException("Banxico no devolvió observaciones del tipo de cambio.");
        }

        var valorTexto = observacion.Series.First().Datos.First().Dato;
        var fechaTexto = observacion.Series.First().Datos.First().Fecha;

        if (!decimal.TryParse(valorTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor))
        {
            throw new InvalidOperationException("No fue posible interpretar el tipo de cambio de Banxico.");
        }

        if (!DateOnly.TryParseExact(fechaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
        {
            throw new InvalidOperationException("No fue posible interpretar la fecha del tipo de cambio.");
        }

        return new BanxicoTipoCambioDto(valor, fecha);
    }
}