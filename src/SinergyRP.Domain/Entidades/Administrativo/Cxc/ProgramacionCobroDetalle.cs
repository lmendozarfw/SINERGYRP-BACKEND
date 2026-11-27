using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ProgramacionCobroDetalle : EntidadBase
{
    public int ProgramacionCobroId { get; private set; }
    public int DocumentoCobroId { get; private set; }
    public decimal MontoProgramado { get; private set; }

    public ProgramacionCobro ProgramacionCobro { get; private set; } = null!;
    public DocumentoCobro DocumentoCobro { get; private set; } = null!;

    public ProgramacionCobroDetalle(int programacionCobroId, int documentoCobroId, decimal montoProgramado)
    {
        ProgramacionCobroId = GuardiaDominio.IdNumerico(programacionCobroId, nameof(programacionCobroId));
        DocumentoCobroId = GuardiaDominio.MayorACero(documentoCobroId, nameof(documentoCobroId));
        if (montoProgramado <= 0)
            throw new ArgumentException("El monto programado debe ser mayor a cero.", nameof(montoProgramado));
        MontoProgramado = montoProgramado;
    }
}