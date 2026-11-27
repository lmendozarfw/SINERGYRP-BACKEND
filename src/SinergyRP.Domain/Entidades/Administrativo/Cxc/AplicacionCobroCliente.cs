using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class AplicacionCobroCliente : EntidadBase
{
    public int CobroClienteId { get; private set; }
    public int DocumentoCobroId { get; private set; }
    public decimal MontoAplicado { get; private set; }

    public CobroCliente CobroCliente { get; private set; } = null!;
    public DocumentoCobro DocumentoCobro { get; private set; } = null!;

    public AplicacionCobroCliente(int cobroClienteId, int documentoCobroId, decimal montoAplicado)
    {
        CobroClienteId = GuardiaDominio.IdNumerico(cobroClienteId, nameof(cobroClienteId));
        DocumentoCobroId = GuardiaDominio.MayorACero(documentoCobroId, nameof(documentoCobroId));
        if (montoAplicado <= 0)
            throw new ArgumentException("El monto aplicado debe ser mayor a cero.", nameof(montoAplicado));
        MontoAplicado = montoAplicado;
    }
}