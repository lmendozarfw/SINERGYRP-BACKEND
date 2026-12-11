using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ClienteDetalleRespuesta(
    int Id,
    string Codigo,
    string RazonSocial,
    string NombreComercial,
    TipoPersona TipoPersona,
    string Rfc,
    string? IdentificadorFiscalExtranjero,
    bool Activo,
    ClasificacionClienteAsignadaRespuesta? Clasificacion,
    InformacionFiscalRespuesta InformacionFiscal,
    InformacionCreditoRespuesta InformacionCredito,
    IReadOnlyList<DomicilioClienteRespuesta> Domicilios,
    IReadOnlyList<ContactoClienteRespuesta> Contactos,
    IReadOnlyList<CuentaBancariaClienteRespuesta> CuentasBancarias)
{
    public static ClienteDetalleRespuesta Mapear(Cliente cliente) =>
        new(
            cliente.Id,
            cliente.Codigo,
            cliente.RazonSocial,
            cliente.NombreComercial,
            cliente.TipoPersona,
            cliente.Rfc,
            cliente.IdentificadorFiscalExtranjero,
            cliente.Activo,
            cliente.Clasificacion is null ? null : new ClasificacionClienteAsignadaRespuesta(
                cliente.Clasificacion.Id, cliente.Clasificacion.Codigo, cliente.Clasificacion.Descripcion, cliente.Clasificacion.Activo),
            new InformacionFiscalRespuesta(
                cliente.RegimenFiscalId,
                cliente.RegimenFiscal?.Descripcion,
                cliente.TipoIvaId,
                cliente.TipoIva?.Nombre,
                cliente.CuentaContable,
                cliente.UsoCfdiPredeterminadoId,
                cliente.UsoCfdiPredeterminado?.Descripcion),
            new InformacionCreditoRespuesta(
                cliente.FormaPagoPredeterminadaId,
                cliente.FormaPagoPredeterminada?.Descripcion,
                cliente.MetodoPagoPredeterminadoId,
                cliente.MetodoPagoPredeterminado?.Descripcion,
                cliente.LimiteCredito,
                cliente.DiasCredito,
                cliente.Observaciones),
            cliente.Domicilios.Select(DomicilioClienteRespuesta.Mapear).ToList(),
            cliente.Contactos.Select(ContactoClienteRespuesta.Mapear).ToList(),
            cliente.CuentasBancarias.Select(CuentaBancariaClienteRespuesta.Mapear).ToList());
}

public sealed record ClasificacionClienteAsignadaRespuesta(int Id, string Codigo, string Descripcion, bool Activo);

public sealed record InformacionFiscalRespuesta(
    int? RegimenFiscalId,
    string? RegimenFiscal,
    int? TipoIvaId,
    string? TipoIva,
    string? CuentaContable,
    int? UsoCfdiPredeterminadoId,
    string? UsoCfdiPredeterminado);

public sealed record InformacionCreditoRespuesta(
    int? FormaPagoPredeterminadaId,
    string? FormaPagoPredeterminada,
    int? MetodoPagoPredeterminadoId,
    string? MetodoPagoPredeterminado,
    decimal? LimiteCredito,
    int? DiasCredito,
    string? Observaciones);

public sealed record DomicilioClienteRespuesta(
    int Id,
    string TipoDomicilio,
    string? Alias,
    string? NombreReceptor,
    string Calle,
    string NumeroExterior,
    string? NumeroInterior,
    string Colonia,
    string CodigoPostal,
    int PaisId,
    int EstadoId,
    int MunicipioId,
    string? Telefono,
    string? Referencias,
    bool EsPrincipal)
{
    public static DomicilioClienteRespuesta Mapear(DomicilioCliente domicilio) =>
        new(
            domicilio.Id,
            domicilio.TipoDomicilio,
            domicilio.Alias,
            domicilio.NombreReceptor,
            domicilio.Calle,
            domicilio.NumeroExterior,
            domicilio.NumeroInterior,
            domicilio.Colonia,
            domicilio.CodigoPostal,
            domicilio.PaisId,
            domicilio.EstadoId,
            domicilio.MunicipioId,
            domicilio.Telefono,
            domicilio.Referencias,
            domicilio.EsPrincipal
        );
}

public sealed record ContactoClienteRespuesta(
    int Id,
    string Nombre,
    string? Puesto,
    string? TipoContacto,
    string? Telefono,
    string? Email,
    bool EsPrincipal)
{
    public static ContactoClienteRespuesta Mapear(ContactoCliente contacto) =>
        new(
            contacto.Id,
            contacto.Nombre,
            contacto.Puesto,
            contacto.TipoContacto,
            contacto.Telefono,
            contacto.Email,
            contacto.EsPrincipal);
}

public sealed record CuentaBancariaClienteRespuesta(
    int Id,
    string Banco,
    string? NombreCuenta,
    string TitularCuenta,
    string? NumeroCuenta,
    string? Clabe,
    int MonedaId,
    string? Observaciones)
{
    public static CuentaBancariaClienteRespuesta Mapear(CuentaBancariaCliente cuenta) =>
        new(
            cuenta.Id,
            cuenta.Banco,
            cuenta.NombreCuenta,
            cuenta.TitularCuenta,
            cuenta.NumeroCuenta,
            cuenta.Clabe,
            cuenta.MonedaId,
            cuenta.Observaciones);
}
