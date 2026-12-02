namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ProveedorRespuesta(
    int Id, string Codigo, string? Rfc, string RazonSocial, string? NombreComercial,
    bool EsPagoContrarrecibo, int RegimenFiscalId, int DiasCredito, int? MonedaPredeterminadaId, bool Activo);
