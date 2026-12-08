using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record CrearEmisorFiscalSolicitud(
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion
);

public sealed record CrearEmisorFiscalComando(
    ContextoOperacion Contexto,
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion
) : ISolicitud<Resultado<int>>;

public sealed class CrearEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio,
    IUnidadNegocioRepositorio unidadNegocioRepositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearEmisorFiscalComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearEmisorFiscalComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var rfc = solicitud.Rfc.Trim().ToUpperInvariant();

        if (await repositorio.ExistePorRfcAsync(ctx.OrganizacionId, rfc, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un emisor fiscal con ese RFC en la organización.");
        }

        if (solicitud.IdUnidadNegocio is int idUnidadNegocio &&
            await unidadNegocioRepositorio.ObtenerPorIdAsync(idUnidadNegocio, ctx.OrganizacionId, ct) is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.Validacion, "La unidad de negocio indicada no existe en la organización.");
        }

        var emisorFiscal = new EmisorFiscal(
            ctx.OrganizacionId,
            solicitud.IdUnidadNegocio,
            rfc,
            solicitud.RazonSocial,
            solicitud.IdRegimenFiscal,
            solicitud.CodigoPostalExpedicion);

        repositorio.Agregar(emisorFiscal);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(emisorFiscal.Id);
    }
}
