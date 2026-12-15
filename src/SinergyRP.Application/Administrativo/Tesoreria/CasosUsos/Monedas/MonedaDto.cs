namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record MonedaDto(int Id, string Codigo, string Nombre, int Decimales, bool Activo);

public sealed record MonedaSelectorDto(int Id, string Nombre);