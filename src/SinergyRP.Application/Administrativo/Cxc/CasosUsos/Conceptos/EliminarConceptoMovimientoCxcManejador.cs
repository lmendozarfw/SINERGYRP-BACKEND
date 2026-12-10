using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record EliminarConceptoMovimientoCxcComando(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarConceptoMovimientoCxcManejador(IConceptoMovimientoCxcRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarConceptoMovimientoCxcComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarConceptoMovimientoCxcComando comando, CancellationToken cancellationToken)
    {
        var concepto = await repositorio.ObtenerPorIdAsync(comando.Id, comando.Contexto.OrganizacionId, cancellationToken);
        if (concepto is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Concepto de movimiento no encontrado.");

        concepto.Desactivar(comando.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(concepto, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(concepto.Id);
    }
}
