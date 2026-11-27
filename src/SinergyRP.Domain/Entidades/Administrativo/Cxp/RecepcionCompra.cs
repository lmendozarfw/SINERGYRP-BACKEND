using System.Collections.ObjectModel;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class RecepcionCompra : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrdenCompraId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaRecepcion { get; private set; }
    public string? ProgramaEntrega { get; private set; }
    public string? Observaciones { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public OrdenCompra OrdenCompra { get; private set; } = null!;

    private readonly Collection<RecepcionCompraPartida> _partidas = new();
    public IReadOnlyCollection<RecepcionCompraPartida> Partidas => _partidas;

    public RecepcionCompra(
        int ordenCompraId,
        string folio,
        DateOnly fechaRecepcion,
        string? programaEntrega,
        int? creadoPorId)
    {
        OrdenCompraId = GuardiaDominio.MayorACero(ordenCompraId, nameof(ordenCompraId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaRecepcion = GuardiaDominio.NormalizarDateOnly(fechaRecepcion, nameof(fechaRecepcion));
        ProgramaEntrega = GuardiaDominio.NormalizarString(programaEntrega, nameof(programaEntrega));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public RecepcionCompraPartida AgregarPartida(int ordenCompraPartidaId, decimal cantidadRecibida)
    {
        if (_partidas.Any(p => p.OrdenCompraPartidaId == ordenCompraPartidaId))
            throw new InvalidOperationException("La partida de la orden ya está en esta recepción.");
        var partida = new RecepcionCompraPartida(Id, ordenCompraPartidaId, cantidadRecibida);
        _partidas.Add(partida);
        return partida;
    }
}