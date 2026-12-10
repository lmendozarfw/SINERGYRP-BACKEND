using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record ActualizarConceptoMovimientoCxcSolicitud(
    string Codigo,
    string Nombre,
    string? Descripcion,
    TipoConceptoMovimientoCxc Tipo,
    NaturalezaMovimientoCxc Naturaleza,
    bool AfectaSaldoCliente,
    bool AfectaSaldoProveedor,
    bool GeneraComplementoPago,
    bool RequiereDocumentoOrigen,
    string? CuentaContable,
    bool Activo);

public sealed record ActualizarConceptoMovimientoCxcComando(ContextoOperacion Contexto, int Id, ActualizarConceptoMovimientoCxcSolicitud Solicitud)
    : ISolicitud<Resultado<ConceptoMovimientoCxcRespuesta>>;

public sealed class ActualizarConceptoMovimientoCxcManejador(IConceptoMovimientoCxcRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarConceptoMovimientoCxcComando, Resultado<ConceptoMovimientoCxcRespuesta>>
{
    public async Task<Resultado<ConceptoMovimientoCxcRespuesta>> Ejecutar(ActualizarConceptoMovimientoCxcComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var concepto = await repositorio.ObtenerPorIdAsync(comando.Id, ctx.OrganizacionId, cancellationToken);
        if (concepto is null)
            return Resultado<ConceptoMovimientoCxcRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Concepto de movimiento no encontrado.");

        var s = comando.Solicitud;
        var codigo = s.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, concepto.Id, cancellationToken))
            return Resultado<ConceptoMovimientoCxcRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un concepto con ese código.");

        concepto.Actualizar(codigo, s.Nombre, s.Descripcion, s.Tipo, s.Naturaleza, s.AfectaSaldoCliente, s.AfectaSaldoProveedor,
            s.GeneraComplementoPago, s.RequiereDocumentoOrigen, s.CuentaContable, s.Activo, ctx.UsuarioId);
        await repositorio.ActualizarAsync(concepto, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ConceptoMovimientoCxcRespuesta>.Ok(ConceptoMovimientoCxcMapa.Desde(concepto));
    }
}
