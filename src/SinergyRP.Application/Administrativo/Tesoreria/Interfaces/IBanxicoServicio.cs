using SinergyRP.Application.Administrativo.Tesoreria.Dtos;

namespace SinergyRP.Application.Administrativo.Tesoreria.Servicios;
public interface IBanxicoServicio
{
    Task<BanxicoTipoCambioDto> ObtenerTipoCambioActual(CancellationToken ct);
}