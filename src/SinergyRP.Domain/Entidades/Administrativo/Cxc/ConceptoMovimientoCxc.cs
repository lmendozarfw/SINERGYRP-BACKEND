using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ConceptoMovimientoCxc : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public int Tipo { get; private set; }
    public int Naturaleza { get; private set; }
    public bool AfectaSaldoCliente { get; private set; }
    public bool AfectaSaldoProveedor { get; private set; }
    public bool GeneraComplementoPago { get; private set; }
    public bool RequiereDocumentoOrigen { get; private set; }
    public string? CuentaContable { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    private ConceptoMovimientoCxc()
    {
    }

    public ConceptoMovimientoCxc(
        int organizacionId,
        string codigo,
        string nombre,
        string? descripcion,
        TipoConceptoMovimientoCxc tipo,
        NaturalezaMovimientoCxc naturaleza,
        bool afectaSaldoCliente,
        bool afectaSaldoProveedor,
        bool generaComplementoPago,
        bool requiereDocumentoOrigen,
        string? cuentaContable,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Aplicar(codigo, nombre, descripcion, tipo, naturaleza, afectaSaldoCliente, afectaSaldoProveedor, generaComplementoPago, requiereDocumentoOrigen, cuentaContable);
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void Actualizar(
        string codigo,
        string nombre,
        string? descripcion,
        TipoConceptoMovimientoCxc tipo,
        NaturalezaMovimientoCxc naturaleza,
        bool afectaSaldoCliente,
        bool afectaSaldoProveedor,
        bool generaComplementoPago,
        bool requiereDocumentoOrigen,
        string? cuentaContable,
        bool activo,
        int actualizadoPorId)
    {
        Aplicar(codigo, nombre, descripcion, tipo, naturaleza, afectaSaldoCliente, afectaSaldoProveedor, generaComplementoPago, requiereDocumentoOrigen, cuentaContable);
        Activo = activo;
        FechaEliminacion = activo ? null : FechaEliminacion ?? DateTime.UtcNow;
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (FechaEliminacion is not null)
            throw new ExcepcionDominio("El concepto ya está eliminado.", TipoErrorDominio.ReglaNegocio);
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    private void Aplicar(
        string codigo,
        string nombre,
        string? descripcion,
        TipoConceptoMovimientoCxc tipo,
        NaturalezaMovimientoCxc naturaleza,
        bool afectaSaldoCliente,
        bool afectaSaldoProveedor,
        bool generaComplementoPago,
        bool requiereDocumentoOrigen,
        string? cuentaContable)
    {
        if (!Enum.IsDefined(tipo))
            throw new ExcepcionDominio("El tipo de concepto no es válido.", TipoErrorDominio.Validacion, nameof(tipo));
        if (!Enum.IsDefined(naturaleza))
            throw new ExcepcionDominio("La naturaleza del movimiento no es válida.", TipoErrorDominio.Validacion, nameof(naturaleza));

        var cargo = naturaleza == NaturalezaMovimientoCxc.Cargo;
        var coherente = tipo switch
        {
            TipoConceptoMovimientoCxc.FacturaVenta or TipoConceptoMovimientoCxc.NotaCargoCliente or TipoConceptoMovimientoCxc.NotaCargoProveedor => cargo,
            TipoConceptoMovimientoCxc.NotaCredito or TipoConceptoMovimientoCxc.Cobro => !cargo,
            _ => false
        };
        if (!coherente)
            throw new ExcepcionDominio("La naturaleza no corresponde al tipo de movimiento.", TipoErrorDominio.Validacion, nameof(naturaleza));

        if (tipo is TipoConceptoMovimientoCxc.FacturaVenta or TipoConceptoMovimientoCxc.NotaCargoCliente or TipoConceptoMovimientoCxc.NotaCredito or TipoConceptoMovimientoCxc.Cobro && !afectaSaldoCliente)
            throw new ExcepcionDominio("Este concepto debe afectar el saldo del cliente.", TipoErrorDominio.Validacion, nameof(afectaSaldoCliente));
        if (tipo == TipoConceptoMovimientoCxc.NotaCargoProveedor && !afectaSaldoProveedor)
            throw new ExcepcionDominio("La nota de cargo a proveedor debe afectar el saldo del proveedor.", TipoErrorDominio.Validacion, nameof(afectaSaldoProveedor));
        if (tipo == TipoConceptoMovimientoCxc.Cobro && (!generaComplementoPago || !requiereDocumentoOrigen))
            throw new ExcepcionDominio("El cobro exige documento de origen y genera complemento de pago.", TipoErrorDominio.Validacion, nameof(generaComplementoPago));

        Codigo = Texto(codigo, 20, nameof(codigo));
        Nombre = Texto(nombre, 120, nameof(nombre));
        Descripcion = Opcional(descripcion, 300, nameof(descripcion));
        Tipo = (int)tipo;
        Naturaleza = (int)naturaleza;
        AfectaSaldoCliente = afectaSaldoCliente;
        AfectaSaldoProveedor = afectaSaldoProveedor;
        GeneraComplementoPago = generaComplementoPago;
        RequiereDocumentoOrigen = requiereDocumentoOrigen;
        CuentaContable = Opcional(cuentaContable, 20, nameof(cuentaContable));
    }

    private static string Texto(string? valor, int maximo, string nombre)
    {
        var texto = GuardiaDominio.NoEsNullOVacio(valor, nombre);
        if (texto.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombre} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombre);
        return texto;
    }

    private static string? Opcional(string? valor, int maximo, string nombre)
    {
        var texto = GuardiaDominio.NormalizarString(valor, nombre);
        if (texto is { Length: > 0 } && texto.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombre} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombre);
        return texto;
    }
}
