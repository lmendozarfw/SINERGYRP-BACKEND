using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Configuracion;

public sealed record GuardarConfiguracionCxcSolicitud(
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
    int DiaSegundoCorte);

public sealed record GuardarConfiguracionCxcComando(ContextoOperacion Contexto, GuardarConfiguracionCxcSolicitud Solicitud)
    : ISolicitud<Resultado<ConfiguracionCxcRespuesta>>;

public sealed class GuardarConfiguracionCxcManejador(IConfiguracionCxcRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<GuardarConfiguracionCxcComando, Resultado<ConfiguracionCxcRespuesta>>
{
    public async Task<Resultado<ConfiguracionCxcRespuesta>> Ejecutar(GuardarConfiguracionCxcComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var s = comando.Solicitud;
        var referencia = await ValidarReferencias(ctx.OrganizacionId, s, cancellationToken);
        if (referencia is not null)
            return Resultado<ConfiguracionCxcRespuesta>.Falla(ErrorOperacion.Validacion, referencia);

        var actual = await repositorio.ObtenerPorOrganizacionAsync(ctx.OrganizacionId, cancellationToken);
        if (actual is null)
        {
            actual = new ConfiguracionCxc(
                ctx.OrganizacionId, ctx.UsuarioId, s.DiasCreditoPredeterminado, s.LimiteCreditoPredeterminado,
                s.MonedaId, s.FormaPagoSatId, s.MetodoPagoSatId, s.UsoCfdiSatId,
                s.CuentaContableClientes, s.CuentaContableIngresos, s.CuentaContableBancos,
                s.GeneraCuentaPorCobrarAlFacturar, s.NotaCreditoDisminuyeSaldo, s.NotaCargoIncrementaSaldo,
                s.CobroExigeDocumento, s.CobroGeneraComplemento, s.DiaPrimerCorte, s.DiaSegundoCorte);
            repositorio.Agregar(actual);
        }
        else
        {
            actual.Actualizar(
                ctx.UsuarioId, s.DiasCreditoPredeterminado, s.LimiteCreditoPredeterminado,
                s.MonedaId, s.FormaPagoSatId, s.MetodoPagoSatId, s.UsoCfdiSatId,
                s.CuentaContableClientes, s.CuentaContableIngresos, s.CuentaContableBancos,
                s.GeneraCuentaPorCobrarAlFacturar, s.NotaCreditoDisminuyeSaldo, s.NotaCargoIncrementaSaldo,
                s.CobroExigeDocumento, s.CobroGeneraComplemento, s.DiaPrimerCorte, s.DiaSegundoCorte);
            await repositorio.ActualizarAsync(actual, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ConfiguracionCxcRespuesta>.Ok(Mapa(actual));
    }

    internal static ConfiguracionCxcRespuesta Mapa(ConfiguracionCxc c) =>
        new(c.Id, true, c.DiasCreditoPredeterminado, c.LimiteCreditoPredeterminado, c.MonedaId, c.FormaPagoSatId,
            c.MetodoPagoSatId, c.UsoCfdiSatId, c.CuentaContableClientes, c.CuentaContableIngresos, c.CuentaContableBancos,
            c.GeneraCuentaPorCobrarAlFacturar, c.NotaCreditoDisminuyeSaldo, c.NotaCargoIncrementaSaldo,
            c.CobroExigeDocumento, c.CobroGeneraComplemento, c.DiaPrimerCorte, c.DiaSegundoCorte);

    private async Task<string?> ValidarReferencias(int organizacionId, GuardarConfiguracionCxcSolicitud s, CancellationToken ct)
    {
        if (s.MonedaId is int moneda && !await repositorio.ExisteMonedaAsync(organizacionId, moneda, ct))
            return "La moneda no existe en la organización.";
        if (s.FormaPagoSatId is int forma && !await repositorio.ExisteFormaPagoSatAsync(forma, ct))
            return "La forma de pago del SAT no existe.";
        if (s.MetodoPagoSatId is int metodo && !await repositorio.ExisteMetodoPagoSatAsync(metodo, ct))
            return "El método de pago del SAT no existe.";
        if (s.UsoCfdiSatId is int uso && !await repositorio.ExisteUsoCfdiSatAsync(uso, ct))
            return "El uso de CFDI del SAT no existe.";
        return null;
    }
}
