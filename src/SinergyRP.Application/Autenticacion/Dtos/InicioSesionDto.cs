namespace SinergyRP.Application.Autenticacion.Dtos;

public sealed record InicioSesionDto(
    string Codigo,
    string Contrasena,
    int IdOrganizacion
);

public sealed record RespuestaInicioSesionDto(
    string TokenAcceso
);

public sealed record RespuestaYoDto(
    int Id,
    string Codigo,
    string Nombre,
    int IdOrganizacion
);