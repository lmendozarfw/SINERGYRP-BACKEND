namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Configuracion;

public sealed record ConfiguracionCxcRespuesta(
    int? Id,
    bool Configurada,
    int? DiasCreditoPredeterminado,
    decimal? LimiteCreditoPredeterminado,
    int? MonedaId,
    int? FormaPagoSatId,
    int? MetodoPagoSatId,
    int? UsoCfdiSatId,
    string? CuentaContableClientes,
    string? CuentaContableIngresos,
    string? CuentaContableBancos,
    bool GeneraCuentaPorCobrarAlFacturar,
    bool NotaCreditoDisminuyeSaldo,
    bool NotaCargoIncrementaSaldo,
    bool CobroExigeDocumento,
    bool CobroGeneraComplemento,
    int DiaPrimerCorte,
    int DiaSegundoCorte)
{
    public static ConfiguracionCxcRespuesta Predeterminada() =>
        new(null, false, null, null, null, null, null, null, null, null, null, true, true, true, true, true, 15, 30);
}
