using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record CrearConceptoMovimientoCxcSolicitud(
    string Codigo,
    string Nombre,
    string? Descripcion,
    TipoConceptoMovimientoCxc Tipo,
    NaturalezaMovimientoCxc Naturaleza,
    bool AfectaSaldoCliente,
    bool AfectaSaldoProveedor,
    bool GeneraComplementoPago,
    bool RequiereDocumentoOrigen,
    string? CuentaContable);

public sealed record CrearConceptoMovimientoCxcComando(ContextoOperacion Contexto, CrearConceptoMovimientoCxcSolicitud Solicitud)
    : ISolicitud<Resultado<ConceptoMovimientoCxcRespuesta>>;

public sealed class CrearConceptoMovimientoCxcManejador(IConceptoMovimientoCxcRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearConceptoMovimientoCxcComando, Resultado<ConceptoMovimientoCxcRespuesta>>
{
    public async Task<Resultado<ConceptoMovimientoCxcRespuesta>> Ejecutar(CrearConceptoMovimientoCxcComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var s = comando.Solicitud;
        var codigo = s.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, null, cancellationToken))
            return Resultado<ConceptoMovimientoCxcRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un concepto con ese código.");

        var concepto = new ConceptoMovimientoCxc(
            ctx.OrganizacionId, codigo, s.Nombre, s.Descripcion, s.Tipo, s.Naturaleza,
            s.AfectaSaldoCliente, s.AfectaSaldoProveedor, s.GeneraComplementoPago, s.RequiereDocumentoOrigen,
            s.CuentaContable, ctx.UsuarioId);
        repositorio.Agregar(concepto);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ConceptoMovimientoCxcRespuesta>.Ok(ConceptoMovimientoCxcMapa.Desde(concepto));
    }
}
