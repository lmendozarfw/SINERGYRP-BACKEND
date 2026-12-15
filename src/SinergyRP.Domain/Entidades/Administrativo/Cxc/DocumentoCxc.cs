using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones;

public class DocumentoCxc : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{    
    // identificacion y pertenencia
    public int IdOrganizacion {get; private set;}
    public int IdUnidadNegocio {get; private set;}
    public int IdEmisorFiscal {get; private set;}
    public int IdCliente {get; private set;}
    public int IdConceptoMovimiento {get; private set;}

    // identificacion del documento
    public TipoDocumento TipoDocumento {get; private set;}
    public string Serie {get; private set;} = string.Empty;
    public string Folio {get; private set;} = string.Empty;

    // fechas
    public DateTime FechaDocumento {get; private set;}
    public DateTime FechaVencimiento {get; private set;}

    // moneda
    public int IdMoneda {get; private set;}
    public int IdTipoCambio {get; private set;}

    // importes en moneda del documento
    public decimal Subtotal {get; private set;}
    public decimal Descuento {get; private set;}
    public decimal ImpuestosTrasladados {get; private set;}
    public decimal ImpuestosRetenidos {get; private set;}
    public decimal total {get; private set;}

    // importe en moneda base
    public decimal TotalMonedaBase {get; private set;}

    // datos fiscales para emision del CFDI
    public int IdFormaPagoSat {get; private set;}
    public int IdMetodoPagoSat {get; private set;}
    public int IdUsoCfdiSat {get; private set;}
    public string Exportacion {get; private set;} = string.Empty;
    public string LugarExpedicion {get; private set;} = string.Empty;

    // procedencia
    public string Origen {get; private set;} = string.Empty;

    // estado del documento
    public EstadoDocumento EstadoDocumento {get; private set;}
    public string Observaciones {get; private set;} = string.Empty;

    // auditoria
    public DateTime FechaCreacion {get;}
    public DateTime? FechaActualizacion {get;}
    public int? CreadoPorId {get;}
    public int? ActualizadoPorId {get;}

    public Organizacion Organizacion {get; private set;} = null!;
    public UnidadNegocio UnidadNegocio {get; private set;} = null!;
    public EmisorFiscal EmisorFiscal {get; private set;} = null!;
    public Cliente Cliente {get; private set;} = null!;
    public ConceptoMovimientoCxc ConceptoMovimiento {get; private set;} = null!;
    public Moneda Moneda {get; private set;} = null!;
    public TipoCambio TipoCambio {get; private set;} = null!;
    public FormaPagoSat FormaPagoSat {get; private set;} = null!;
    public MetodoPagoSat MetodoPagoSat {get; private set;} = null!;
    public UsoCfdiSat UsoCfdiSat {get; private set;} = null!;
    public Usuario CreadoPor {get; private set;} = null!;
    public Usuario ActualizadoPor {get; private set;} = null!;
}