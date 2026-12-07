using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record EmisorFiscalDto(
    int Id,
    int IdOrganizacion,
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion,
    bool Activo)
{
    public static EmisorFiscalDto Desde(EmisorFiscal emisorFiscal) => new(
        emisorFiscal.Id,
        emisorFiscal.IdOrganizacion,
        emisorFiscal.IdUnidadNegocio,
        emisorFiscal.Rfc,
        emisorFiscal.RazonSocial,
        emisorFiscal.IdRegimenFiscal,
        emisorFiscal.CodigoPostalExpedicion,
        emisorFiscal.Activo);
}
