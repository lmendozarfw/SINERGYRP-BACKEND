using SinergyRP.Application.Administrativo.Cxp.CasosUsos.Facturas;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Reportes;

public sealed record EstadoCuentaCxpRespuesta(int ProveedorId, string RazonSocial, decimal SaldoTotal, IReadOnlyList<FacturaProveedorRespuesta> Facturas);

public sealed record EstadoCuentaCxpConsulta(ContextoOperacion Contexto, int ProveedorId) : ISolicitud<Resultado<EstadoCuentaCxpRespuesta>>;

public sealed class EstadoCuentaCxpManejador(IProveedorRepositorio proveedores, IFacturaProveedorRepositorio facturas)
    : IManejadorSolicitud<EstadoCuentaCxpConsulta, Resultado<EstadoCuentaCxpRespuesta>>
{
    public async Task<Resultado<EstadoCuentaCxpRespuesta>> Ejecutar(EstadoCuentaCxpConsulta solicitud, CancellationToken cancellationToken)
    {
        var proveedor = await proveedores.ObtenerPorIdAsync(solicitud.ProveedorId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<EstadoCuentaCxpRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        var lista = (await facturas.ListarAsync(solicitud.Contexto.OrganizacionId, proveedor.Id, false, cancellationToken))
            .Select(RegistrarFacturaProveedorManejador.Mapa)
            .ToList();
        return Resultado<EstadoCuentaCxpRespuesta>.Ok(
            new EstadoCuentaCxpRespuesta(proveedor.Id, proveedor.RazonSocial, lista.Sum(f => f.SaldoPendiente), lista));
    }
}
