using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class ProgramacionPago : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaProgramacion { get; private set; }
    public int DiaCorrida { get; private set; }
    public EstadoProgramacionPago Estado { get; private set; }
    public decimal MontoTotal { get; private set; }
    public string? Observaciones { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    private readonly Collection<ProgramacionPagoDetalle> _detalles = new();
    public IReadOnlyCollection<ProgramacionPagoDetalle> Detalles => _detalles;

    public ProgramacionPago(int organizacionId, string folio, DateOnly fechaProgramacion, int diaCorrida, int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaProgramacion = GuardiaDominio.NormalizarDateOnly(fechaProgramacion, nameof(fechaProgramacion));
        if (diaCorrida is not (15 or 30))
            throw new ArgumentException("El día de corrida debe ser 15 o 30.", nameof(diaCorrida));
        DiaCorrida = diaCorrida;
        Estado = EstadoProgramacionPago.Borrador;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public ProgramacionPagoDetalle AgregarDetalle(int facturaProveedorId, decimal montoProgramado, bool incluirEnPago)
    {
        if (Estado != EstadoProgramacionPago.Borrador)
            throw new InvalidOperationException("Solo una programación en borrador admite partidas.");
        if (_detalles.Any(d => d.FacturaProveedorId == facturaProveedorId))
            throw new InvalidOperationException("La factura ya está en la programación.");
        var detalle = new ProgramacionPagoDetalle(Id, facturaProveedorId, montoProgramado, incluirEnPago);
        _detalles.Add(detalle);
        MontoTotal = _detalles.Where(d => d.IncluirEnPago).Sum(d => d.MontoProgramado);
        return detalle;
    }

    public void EnviarARevision(int actualizadoPorId) => Transitar(EstadoProgramacionPago.Borrador, EstadoProgramacionPago.EnRevision, actualizadoPorId);

    public void Autorizar(int actualizadoPorId) => Transitar(EstadoProgramacionPago.EnRevision, EstadoProgramacionPago.Autorizada, actualizadoPorId);

    public void Rechazar(int actualizadoPorId)
    {
        if (Estado != EstadoProgramacionPago.EnRevision)
            throw new InvalidOperationException("Solo una programación en revisión puede rechazarse.");
        Estado = EstadoProgramacionPago.Rechazada;
        Tocar(actualizadoPorId);
    }

    public void MarcarEjecutada(int actualizadoPorId) => Transitar(EstadoProgramacionPago.Autorizada, EstadoProgramacionPago.Ejecutada, actualizadoPorId);

    private void Transitar(EstadoProgramacionPago esperado, EstadoProgramacionPago nuevo, int actualizadoPorId)
    {
        if (Estado != esperado)
            throw new InvalidOperationException($"La programación debe estar en estado {esperado}.");
        Estado = nuevo;
        Tocar(actualizadoPorId);
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}