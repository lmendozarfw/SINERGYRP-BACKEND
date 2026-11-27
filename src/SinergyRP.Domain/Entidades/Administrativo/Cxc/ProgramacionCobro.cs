using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ProgramacionCobro : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaProgramacion { get; private set; }
    public EstadoProgramacionCobro Estado { get; private set; }
    public decimal MontoTotal { get; private set; }
    public string? Observaciones { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;

    private readonly Collection<ProgramacionCobroDetalle> _detalles = new();
    public IReadOnlyCollection<ProgramacionCobroDetalle> Detalles => _detalles;

    public ProgramacionCobro(int organizacionId, string folio, DateOnly fechaProgramacion, int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaProgramacion = GuardiaDominio.NormalizarDateOnly(fechaProgramacion, nameof(fechaProgramacion));
        Estado = EstadoProgramacionCobro.Borrador;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public ProgramacionCobroDetalle AgregarDetalle(int documentoCobroId, decimal montoProgramado)
    {
        if (Estado != EstadoProgramacionCobro.Borrador)
            throw new InvalidOperationException("Solo una programación en borrador admite partidas.");
        if (_detalles.Any(d => d.DocumentoCobroId == documentoCobroId))
            throw new InvalidOperationException("El documento ya está en la programación.");
        var detalle = new ProgramacionCobroDetalle(Id, documentoCobroId, montoProgramado);
        _detalles.Add(detalle);
        MontoTotal = _detalles.Sum(d => d.MontoProgramado);
        return detalle;
    }

    public void EnviarARevision(int actualizadoPorId) => Transitar(EstadoProgramacionCobro.Borrador, EstadoProgramacionCobro.EnRevision, actualizadoPorId);

    public void Autorizar(int actualizadoPorId) => Transitar(EstadoProgramacionCobro.EnRevision, EstadoProgramacionCobro.Autorizada, actualizadoPorId);

    public void Rechazar(int actualizadoPorId)
    {
        if (Estado != EstadoProgramacionCobro.EnRevision)
            throw new InvalidOperationException("Solo una programación en revisión puede rechazarse.");
        Estado = EstadoProgramacionCobro.Rechazada;
        Tocar(actualizadoPorId);
    }

    public void MarcarEjecutada(int actualizadoPorId) => Transitar(EstadoProgramacionCobro.Autorizada, EstadoProgramacionCobro.Ejecutada, actualizadoPorId);

    private void Transitar(EstadoProgramacionCobro esperado, EstadoProgramacionCobro nuevo, int actualizadoPorId)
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