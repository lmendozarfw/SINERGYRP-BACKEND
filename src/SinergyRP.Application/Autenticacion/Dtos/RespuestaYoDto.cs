public sealed record RespuestaYoDto(
    string Nombre,
    string Codigo,
    List<string> Permisos,
    List<string> Roles
);