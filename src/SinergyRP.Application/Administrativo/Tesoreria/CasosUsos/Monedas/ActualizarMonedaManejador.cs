using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ActualizarMonedaComando(ContextoOperacion Contexto, ActualizarMonedaSolicitud Solicitud) : ISolicitud<Resultado<int>>;

public sealed class ActualizarMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarMonedaComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarMonedaComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var moneda = await repositorio.ObtenerPorIdAsync(datos.Id, ctx.OrganizacionId, ct);
        if (moneda is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, datos.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una moneda con ese código.");

        moneda.Actualizar(codigo, datos.Nombre, datos.Decimales, ctx.UsuarioId);
        await repositorio.ActualizarAsync(moneda, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(moneda.Id);
    }
}
