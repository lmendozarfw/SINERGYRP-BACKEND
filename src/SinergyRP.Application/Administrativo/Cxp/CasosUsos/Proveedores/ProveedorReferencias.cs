using SinergyRP.Application.Administrativo.Cxp.Repositorios;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

internal static class ProveedorReferencias
{
    public static async Task<string?> Cabecera(
        IProveedorRepositorio repositorio, int organizacionId, int regimenFiscalId, int? monedaId,
        int? formaPagoId, int? metodoPagoId, CancellationToken cancellationToken)
    {
        if (!await repositorio.ExisteRegimenFiscalAsync(regimenFiscalId, cancellationToken))
            return "El régimen fiscal no existe.";
        if (monedaId is int moneda && !await repositorio.ExisteMonedaAsync(organizacionId, moneda, cancellationToken))
            return "La moneda no existe en la organización.";
        if (formaPagoId is int forma && !await repositorio.ExisteFormaPagoSatAsync(forma, cancellationToken))
            return "La forma de pago del SAT no existe.";
        if (metodoPagoId is int metodo && !await repositorio.ExisteMetodoPagoSatAsync(metodo, cancellationToken))
            return "El método de pago del SAT no existe.";
        return null;
    }

    public static async Task<string?> Moneda(IProveedorRepositorio repositorio, int organizacionId, int monedaId, CancellationToken cancellationToken) =>
        await repositorio.ExisteMonedaAsync(organizacionId, monedaId, cancellationToken) ? null : "La moneda no existe en la organización.";

    public static async Task<string?> Municipio(IProveedorRepositorio repositorio, int municipioId, CancellationToken cancellationToken) =>
        await repositorio.ExisteMunicipioAsync(municipioId, cancellationToken) ? null : "El municipio no existe.";

    public static async Task<string?> Unidad(IProveedorRepositorio repositorio, int organizacionId, int unidadNegocioId, CancellationToken cancellationToken) =>
        await repositorio.ExisteUnidadNegocioAsync(organizacionId, unidadNegocioId, cancellationToken) ? null : "La unidad de negocio no existe en la organización.";
}
