namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ProveedorRespuesta(
    int Id, string Codigo, string Rfc, string RazonSocial, string? NombreComercial,
    bool RequiereContrarrecibo, string? Clabe, string? Banco, string Moneda, bool Activo);
