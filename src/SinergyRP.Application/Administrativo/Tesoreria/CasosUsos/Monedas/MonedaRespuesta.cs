namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record MonedaRespuesta(int Id, int IdOrganizacion, string Codigo, string Nombre, int Decimales, bool Activo);
