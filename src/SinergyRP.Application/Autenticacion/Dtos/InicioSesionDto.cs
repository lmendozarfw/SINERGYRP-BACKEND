namespace SinergyRP.Application.Autenticacion.Dtos;

public sealed record InicioSesionDto(
    string Codigo,
    string Contrasena,
    int IdOrganizacion
);

public sealed record RespuestaInicioSesionDto(
    string TokenAcceso,
    string tokenRenovacion
);
