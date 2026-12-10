using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ContactoProveedorRespuesta(
    int Id, string Nombre, string? Puesto, string? TipoContacto, string? Telefono, string? Email, bool EsPrincipal, bool Activo);

public sealed record DomicilioProveedorRespuesta(
    int Id, string TipoDomicilio, string? Alias, string Calle, string NumeroExterior, string? NumeroInterior,
    string Colonia, string CodigoPostal, string Localidad, int MunicipioId, string? Telefono, string? Referencias,
    bool EsPrincipal, bool Activo);

public sealed record CuentaBancariaProveedorRespuesta(
    int Id, string Banco, string? NombreCuenta, string? TitularCuenta, string? NumeroCuenta, string? Clabe,
    int MonedaId, string? Swift, string? Observaciones, bool Activo);

public sealed record ProveedorUnidadNegocioRespuesta(
    int Id, int UnidadNegocioId, bool EsPrincipal, DateOnly? FechaInicio, DateOnly? FechaFin);

public sealed record ProveedorDetalleRespuesta(
    int Id, string Codigo, string? Rfc, string RazonSocial, string? NombreComercial, string? TipoPersona,
    string? IdentificadorFiscalExtranjero, int RegimenFiscalId, string? CuentaContable, int DiasCredito,
    decimal? LimiteCredito, int? MonedaPredeterminadaId, int? FormaPagoPredeterminadaId, int? MetodoPagoPredeterminadoId,
    bool EsPagoContrarrecibo, string? Observaciones, bool Activo, DateOnly FechaAlta,
    IReadOnlyList<ContactoProveedorRespuesta> Contactos,
    IReadOnlyList<DomicilioProveedorRespuesta> Domicilios,
    IReadOnlyList<CuentaBancariaProveedorRespuesta> CuentasBancarias,
    IReadOnlyList<ProveedorUnidadNegocioRespuesta> UnidadesNegocio);

public sealed record ProveedorSelectorRespuesta(int Id, string Codigo, string RazonSocial);

public static class ProveedorMapa
{
    public static ProveedorRespuesta Resumen(Proveedor proveedor) =>
        new(proveedor.Id, proveedor.Codigo, proveedor.Rfc, proveedor.RazonSocial, proveedor.NombreComercial,
            proveedor.EsPagoContrarrecibo, proveedor.RegimenFiscalId, proveedor.DiasCredito,
            proveedor.MonedaPredeterminadaId, proveedor.Activo);

    public static ProveedorDetalleRespuesta Detalle(Proveedor proveedor) =>
        new(proveedor.Id, proveedor.Codigo, proveedor.Rfc, proveedor.RazonSocial, proveedor.NombreComercial, proveedor.TipoPersona,
            proveedor.IdentificadorFiscalExtranjero, proveedor.RegimenFiscalId, proveedor.CuentaContable, proveedor.DiasCredito,
            proveedor.LimiteCredito, proveedor.MonedaPredeterminadaId, proveedor.FormaPagoPredeterminadaId,
            proveedor.MetodoPagoPredeterminadoId, proveedor.EsPagoContrarrecibo, proveedor.Observaciones, proveedor.Activo,
            proveedor.FechaAlta,
            proveedor.Contactos.Select(c => new ContactoProveedorRespuesta(c.Id, c.Nombre, c.Puesto, c.TipoContacto, c.Telefono, c.Email, c.EsPrincipal, c.Activo)).ToList(),
            proveedor.Domicilios.Select(d => new DomicilioProveedorRespuesta(d.Id, d.TipoDomicilio, d.Alias, d.Calle, d.NumeroExterior, d.NumeroInterior, d.Colonia, d.CodigoPostal, d.Localidad, d.MunicipioId, d.Telefono, d.Referencias, d.EsPrincipal, d.Activo)).ToList(),
            proveedor.CuentasBancarias.Select(c => new CuentaBancariaProveedorRespuesta(c.Id, c.Banco, c.NombreCuenta, c.TitularCuenta, c.NumeroCuenta, c.Clabe, c.MonedaId, c.Swift, c.Observaciones, c.Activo)).ToList(),
            proveedor.UnidadesNegocio.Select(u => new ProveedorUnidadNegocioRespuesta(u.Id, u.UnidadNegocioId, u.EsPrincipal, u.FechaInicio, u.FechaFin)).ToList());

    public static ProveedorSelectorRespuesta Selector(Proveedor proveedor) =>
        new(proveedor.Id, proveedor.Codigo, proveedor.RazonSocial);
}
