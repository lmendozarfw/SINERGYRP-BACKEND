namespace SinergyRP.Infrastructure.Servicios.Banxico;

public sealed class OpcionesBanxico
{
    public const string CON_NOMBRE_SECCION = "Banxico";

    public string UrlBase { get; init; } = string.Empty;
    public string SerieTipoCambioFix { get; init; } = string.Empty;
    public string TokenSeries { get; init; } = string.Empty;
    public string MonedaBase { get; init; } = string.Empty;
}