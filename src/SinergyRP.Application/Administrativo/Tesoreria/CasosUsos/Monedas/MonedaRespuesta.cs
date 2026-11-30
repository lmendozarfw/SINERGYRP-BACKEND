namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record MonedaRespuesta(Guid Id, string Codigo, string Nombre, int Decimales, bool Activo);
