namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ClienteRespuesta(int Id, string Codigo, string? Rfc, string RazonSocial, string? NombreComercial, bool Activo);
