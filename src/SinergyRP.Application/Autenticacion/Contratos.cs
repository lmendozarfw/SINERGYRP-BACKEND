using System.ComponentModel.DataAnnotations;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Autenticacion;

public sealed record SolicitudLogin(
    [Required, MaxLength(50)] string Codigo,
    [Required, MaxLength(200)] string Contrasena,
    [MaxLength(50)] string? OrganizacionCodigo);

public sealed record SolicitudRenovacion([Required, MaxLength(200)] string TokenRenovacion);

public sealed record SolicitudCambiarPassword(
    [Required, MaxLength(200)] string ContrasenaActual,
    [Required, MinLength(8), MaxLength(200)] string ContrasenaNueva);

public sealed record UsuarioAutenticado(
    int Id, string Codigo, string Nombre,
    int OrganizacionId, string OrganizacionCodigo,
    IReadOnlyList<string> Roles, bool DebeCambiarPassword);

public sealed record RespuestaAutenticacion(
    string TokenAcceso, DateTime TokenAccesoExpiraEn,
    string TokenRenovacion, DateTime TokenRenovacionExpiraEn,
    UsuarioAutenticado Usuario);

public enum ErrorAutenticacion
{
    CredencialesInvalidas,
    OrganizacionRequerida,
    TokenInvalido,
    ContrasenaInvalida
}

public sealed record ResultadoAuth<T>(T? Datos, ErrorAutenticacion? Error)
{
    public bool Exito => Error is null;
    public static ResultadoAuth<T> Ok(T datos) => new(datos, null);
    public static ResultadoAuth<T> Falla(ErrorAutenticacion error) => new(default, error);
}

public sealed record MembresiaOrganizacion(
    int OrganizacionId, string OrganizacionCodigo, IReadOnlyList<string> Roles);

public interface IRepositorioAutenticacion
{
    Task<Usuario?> ObtenerUsuarioPorCodigoAsync(string codigo, CancellationToken ct);
    Task<Usuario?> ObtenerUsuarioPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<MembresiaOrganizacion>> ObtenerMembresiasAsync(int usuarioId, CancellationToken ct);
    Task<TokenRenovacion?> ObtenerTokenPorHashAsync(string hash, CancellationToken ct);
    void AgregarToken(TokenRenovacion token);
    Task RevocarTokensDeUsuarioAsync(int usuarioId, int? organizacionId, CancellationToken ct);
}

public interface IServicioAutenticacion
{
    Task<ResultadoAuth<RespuestaAutenticacion>> LoginAsync(SolicitudLogin s, CancellationToken ct);
    Task<ResultadoAuth<RespuestaAutenticacion>> RenovarAsync(string tokenRenovacion, CancellationToken ct);
    Task LogoutAsync(string tokenRenovacion, CancellationToken ct);
    Task<ResultadoAuth<bool>> CambiarPasswordAsync(int usuarioId, SolicitudCambiarPassword s, CancellationToken ct);
}