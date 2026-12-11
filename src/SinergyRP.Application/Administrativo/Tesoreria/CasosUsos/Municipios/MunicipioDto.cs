namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record MunicipioDto(int Id, string Codigo, string Nombre, int IdEstado);

public sealed record MunicipioSelectorDto(int Id, string Nombre);