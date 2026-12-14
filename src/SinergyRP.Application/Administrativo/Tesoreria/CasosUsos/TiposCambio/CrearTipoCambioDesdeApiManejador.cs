using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposCambio;

public record CrearTipoCambioDesdeApicomando(
    decimal TipoCambio,
    DateOnly Fecha,
    string CodigoMonedaOrigen,
    string CodigoMonedaDestino
) : ISolicitud<Resultado<int>>;

public sealed class CrearTipoCambioDesdeApiManejador(
    ITipoCambioRepositorio repositorio,
    IMonedaRepositorio monedaRepositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearTipoCambioDesdeApicomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearTipoCambioDesdeApicomando solicitud, CancellationToken ct)
    {   
        var monedaOrigen = await monedaRepositorio.ObtenerPorCodigoAsync(solicitud.CodigoMonedaOrigen.Trim().ToUpperInvariant(), ct);
        var monedaDestino = await monedaRepositorio.ObtenerPorCodigoAsync(solicitud.CodigoMonedaDestino.Trim().ToUpperInvariant(), ct);
        Console.WriteLine($"Moneda origen: {monedaOrigen?.Id} {monedaOrigen?.Codigo}");
        Console.WriteLine($"Moneda destino: {monedaDestino?.Id} {monedaDestino?.Codigo}");
        if (monedaOrigen is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, $"No se ha registrado la moneda origen con código: {solicitud.CodigoMonedaOrigen}.");
        }
        if (monedaDestino is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, $"No se ha registrado la moneda destino con código: {solicitud.CodigoMonedaDestino}.");
        }
        if (await repositorio.ExistePorMonedaIdOrigenIdDestino(monedaOrigen.Id, monedaDestino.Id, solicitud.Fecha, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de cambio para ese par de monedas en la fecha indicada.");
        }
        Console.WriteLine("No existe un registro previo");
        try
        {
            var tipoCambio = new TipoCambio(
                monedaOrigen.Id,
                monedaDestino.Id,
                solicitud.Fecha,
                solicitud.TipoCambio,
                "BANXICO A TRAVES DE API"
            );
            await repositorio.AgregarAsync(tipoCambio, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return Resultado<int>.Ok(tipoCambio.Id);
        } catch (Exception ex)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }
}
