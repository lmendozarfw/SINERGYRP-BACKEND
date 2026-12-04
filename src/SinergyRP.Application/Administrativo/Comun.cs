namespace SinergyRP.Application.Administrativo;

/// <summary>
/// Códigos de rol del catálogo de seguridad exigidos por el flujo de tesorería
/// (Tesorería prepara, Dirección autoriza).
/// </summary>
public static class RolesFlujoTesoreria
{
    /// <summary>Prepara programaciones de pago y de cobranza.</summary>
    public const string Tesoreria = "TESORERIA";

    /// <summary>Autoriza o rechaza la programación enviada a revisión.</summary>
    public const string Direccion = "DIRECCION";
}

/// <summary>Usuario y organización tomados del token de acceso.</summary>
public sealed record ContextoOperacion(int UsuarioId, int OrganizacionId, Guid idSesion, IReadOnlyList<string> Roles);

/// <summary>Errores de negocio del módulo administrativo.</summary>
public enum ErrorOperacion
{
    NoEncontrado,
    Duplicado,
    Validacion,
    EstadoInvalido,
    NoAutorizado
}

/// <summary>Resultado de una operación de aplicación, con dato o detalle del fallo.</summary>
public sealed record ResultadoOperacion<T>(T? Datos, ErrorOperacion? Error, string? Detalle)
{
    public bool Exito => Error is null;
    public static ResultadoOperacion<T> Ok(T datos) => new(datos, null, null);
    public static ResultadoOperacion<T> Falla(ErrorOperacion error, string detalle) => new(default, error, detalle);
}

/// <summary>Calcula la corrida financiera del día 15 o 30 a partir de una fecha.</summary>
public static class CalendarioCorrida
{
    public static DateOnly Proxima(DateOnly fecha)
    {
        if (fecha.Day < 15)
            return new DateOnly(fecha.Year, fecha.Month, 15);

        var cierre = Math.Min(30, DateTime.DaysInMonth(fecha.Year, fecha.Month));
        if (fecha.Day < cierre)
            return new DateOnly(fecha.Year, fecha.Month, cierre);

        var siguiente = fecha.AddMonths(1);
        return new DateOnly(siguiente.Year, siguiente.Month, 15);
    }

    public static int Dia(DateOnly fecha) => fecha.Day >= 28 ? 30 : 15;

    public static string RangoAntiguedad(int dias) => dias switch
    {
        <= 30 => "0-30",
        <= 60 => "31-60",
        <= 90 => "61-90",
        <= 120 => "91-120",
        _ => "Mas de 120"
    };
}
