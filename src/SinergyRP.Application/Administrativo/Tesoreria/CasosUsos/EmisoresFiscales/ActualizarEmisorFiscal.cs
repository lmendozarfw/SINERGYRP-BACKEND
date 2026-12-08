using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record ActualizarEmisorFiscalSolicitud(
    int Id,
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion
);

public sealed record ActualizarEmisorFiscalComando(
    ContextoOperacion Contexto,
    int Id,
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio,
    IUnidadNegocioRepositorio unidadNegocioRepositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarEmisorFiscalComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarEmisorFiscalComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;

        var emisorFiscal = await repositorio.ObtenerPorIdAsync(solicitud.Id, ctx.OrganizacionId, ct);
        if (emisorFiscal is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.");
        }

        var rfc = solicitud.Rfc.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorRfcAsync(ctx.OrganizacionId, rfc, solicitud.Id, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un emisor fiscal con ese RFC en la organización.");
        }

        if (solicitud.IdUnidadNegocio is int idUnidadNegocio &&
            await unidadNegocioRepositorio.ObtenerPorIdAsync(idUnidadNegocio, ctx.OrganizacionId, ct) is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La unidad de negocio indicada no existe en la organización.");
        }

        emisorFiscal.Actualizar(
            solicitud.IdUnidadNegocio,
            rfc,
            solicitud.RazonSocial,
            solicitud.IdRegimenFiscal,
            solicitud.CodigoPostalExpedicion);

        await repositorio.ActualizarAsync(emisorFiscal, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(emisorFiscal.Id);
    }
}
