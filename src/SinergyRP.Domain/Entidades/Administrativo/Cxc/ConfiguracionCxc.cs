using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ConfiguracionCxc : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int? DiasCreditoPredeterminado { get; private set; }
    public decimal? LimiteCreditoPredeterminado { get; private set; }
    public int? MonedaId { get; private set; }
    public int? FormaPagoSatId { get; private set; }
    public int? MetodoPagoSatId { get; private set; }
    public int? UsoCfdiSatId { get; private set; }
    public string? CuentaContableClientes { get; private set; }
    public string? CuentaContableIngresos { get; private set; }
    public string? CuentaContableBancos { get; private set; }
    public bool GeneraCuentaPorCobrarAlFacturar { get; private set; }
    public bool NotaCreditoDisminuyeSaldo { get; private set; }
    public bool NotaCargoIncrementaSaldo { get; private set; }
    public bool CobroExigeDocumento { get; private set; }
    public bool CobroGeneraComplemento { get; private set; }
    public int DiaPrimerCorte { get; private set; }
    public int DiaSegundoCorte { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    private ConfiguracionCxc()
    {
    }

    public ConfiguracionCxc(
        int organizacionId,
        int? creadoPorId,
        int? diasCreditoPredeterminado,
        decimal? limiteCreditoPredeterminado,
        int? monedaId,
        int? formaPagoSatId,
        int? metodoPagoSatId,
        int? usoCfdiSatId,
        string? cuentaContableClientes,
        string? cuentaContableIngresos,
        string? cuentaContableBancos,
        bool generaCuentaPorCobrarAlFacturar,
        bool notaCreditoDisminuyeSaldo,
        bool notaCargoIncrementaSaldo,
        bool cobroExigeDocumento,
        bool cobroGeneraComplemento,
        int diaPrimerCorte,
        int diaSegundoCorte)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Aplicar(
            diasCreditoPredeterminado,
            limiteCreditoPredeterminado,
            monedaId,
            formaPagoSatId,
            metodoPagoSatId,
            usoCfdiSatId,
            cuentaContableClientes,
            cuentaContableIngresos,
            cuentaContableBancos,
            generaCuentaPorCobrarAlFacturar,
            notaCreditoDisminuyeSaldo,
            notaCargoIncrementaSaldo,
            cobroExigeDocumento,
            cobroGeneraComplemento,
            diaPrimerCorte,
            diaSegundoCorte);
        FechaCreacion = DateTime.UtcNow;
    }

    public void Actualizar(
        int actualizadoPorId,
        int? diasCreditoPredeterminado,
        decimal? limiteCreditoPredeterminado,
        int? monedaId,
        int? formaPagoSatId,
        int? metodoPagoSatId,
        int? usoCfdiSatId,
        string? cuentaContableClientes,
        string? cuentaContableIngresos,
        string? cuentaContableBancos,
        bool generaCuentaPorCobrarAlFacturar,
        bool notaCreditoDisminuyeSaldo,
        bool notaCargoIncrementaSaldo,
        bool cobroExigeDocumento,
        bool cobroGeneraComplemento,
        int diaPrimerCorte,
        int diaSegundoCorte)
    {
        Aplicar(
            diasCreditoPredeterminado,
            limiteCreditoPredeterminado,
            monedaId,
            formaPagoSatId,
            metodoPagoSatId,
            usoCfdiSatId,
            cuentaContableClientes,
            cuentaContableIngresos,
            cuentaContableBancos,
            generaCuentaPorCobrarAlFacturar,
            notaCreditoDisminuyeSaldo,
            notaCargoIncrementaSaldo,
            cobroExigeDocumento,
            cobroGeneraComplemento,
            diaPrimerCorte,
            diaSegundoCorte);
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    private void Aplicar(
        int? diasCreditoPredeterminado,
        decimal? limiteCreditoPredeterminado,
        int? monedaId,
        int? formaPagoSatId,
        int? metodoPagoSatId,
        int? usoCfdiSatId,
        string? cuentaContableClientes,
        string? cuentaContableIngresos,
        string? cuentaContableBancos,
        bool generaCuentaPorCobrarAlFacturar,
        bool notaCreditoDisminuyeSaldo,
        bool notaCargoIncrementaSaldo,
        bool cobroExigeDocumento,
        bool cobroGeneraComplemento,
        int diaPrimerCorte,
        int diaSegundoCorte)
    {
        if (diasCreditoPredeterminado < 0)
            throw new ExcepcionDominio("Los días de crédito no pueden ser negativos.", TipoErrorDominio.Validacion, nameof(diasCreditoPredeterminado));
        if (limiteCreditoPredeterminado < 0)
            throw new ExcepcionDominio("El límite de crédito no puede ser negativo.", TipoErrorDominio.Validacion, nameof(limiteCreditoPredeterminado));

        DiasCreditoPredeterminado = diasCreditoPredeterminado;
        LimiteCreditoPredeterminado = limiteCreditoPredeterminado;
        MonedaId = GuardiaDominio.NormalizarIdOpcional(monedaId, nameof(monedaId));
        FormaPagoSatId = GuardiaDominio.NormalizarIdOpcional(formaPagoSatId, nameof(formaPagoSatId));
        MetodoPagoSatId = GuardiaDominio.NormalizarIdOpcional(metodoPagoSatId, nameof(metodoPagoSatId));
        UsoCfdiSatId = GuardiaDominio.NormalizarIdOpcional(usoCfdiSatId, nameof(usoCfdiSatId));
        CuentaContableClientes = Cuenta(cuentaContableClientes, nameof(cuentaContableClientes));
        CuentaContableIngresos = Cuenta(cuentaContableIngresos, nameof(cuentaContableIngresos));
        CuentaContableBancos = Cuenta(cuentaContableBancos, nameof(cuentaContableBancos));
        GeneraCuentaPorCobrarAlFacturar = generaCuentaPorCobrarAlFacturar;
        NotaCreditoDisminuyeSaldo = notaCreditoDisminuyeSaldo;
        NotaCargoIncrementaSaldo = notaCargoIncrementaSaldo;
        CobroExigeDocumento = cobroExigeDocumento;
        CobroGeneraComplemento = cobroGeneraComplemento;
        DiaPrimerCorte = Corte(diaPrimerCorte, nameof(diaPrimerCorte));
        DiaSegundoCorte = Corte(diaSegundoCorte, nameof(diaSegundoCorte));
        if (DiaPrimerCorte == DiaSegundoCorte)
            throw new ExcepcionDominio("Los cortes de cobranza deben ser días distintos.", TipoErrorDominio.Validacion, nameof(diaSegundoCorte));
    }

    private static int Corte(int dia, string nombre)
    {
        if (dia is < 1 or > 31)
            throw new ExcepcionDominio("El día de corte debe estar entre 1 y 31.", TipoErrorDominio.Validacion, nombre);
        return dia;
    }

    private static string? Cuenta(string? valor, string nombre)
    {
        var cuenta = GuardiaDominio.NormalizarString(valor, nombre);
        if (cuenta is { Length: > 20 })
            throw new ExcepcionDominio("La cuenta contable no puede exceder 20 caracteres.", TipoErrorDominio.Validacion, nombre);
        return cuenta;
    }
}
