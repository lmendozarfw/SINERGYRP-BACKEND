using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class CobroCliente : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int ClienteId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaCobro { get; private set; }
    public decimal Monto { get; private set; }
    public string? ReferenciaBancaria { get; private set; }
    public string? ComplementoPagoUuid { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Cliente Cliente { get; private set; } = null!;

    private readonly Collection<AplicacionCobroCliente> _aplicaciones = new();
    public IReadOnlyCollection<AplicacionCobroCliente> Aplicaciones => _aplicaciones;

    public CobroCliente(
        int organizacionId,
        int clienteId,
        string folio,
        DateOnly fechaCobro,
        decimal monto,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaCobro = GuardiaDominio.NormalizarDateOnly(fechaCobro, nameof(fechaCobro));
        if (monto <= 0)
            throw new ArgumentException("El monto del cobro debe ser mayor a cero.", nameof(monto));
        Monto = monto;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public void RegistrarComplemento(string? referenciaBancaria, string? complementoPagoUuid, int actualizadoPorId)
    {
        ReferenciaBancaria = GuardiaDominio.NormalizarString(referenciaBancaria, nameof(referenciaBancaria));
        ComplementoPagoUuid = GuardiaDominio.NormalizarString(complementoPagoUuid, nameof(complementoPagoUuid));
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    public AplicacionCobroCliente AgregarAplicacion(int documentoCobroId, decimal montoAplicado)
    {
        if (_aplicaciones.Any(a => a.DocumentoCobroId == documentoCobroId))
            throw new InvalidOperationException("El documento ya tiene una aplicación en este cobro.");
        var aplicacion = new AplicacionCobroCliente(Id, documentoCobroId, montoAplicado);
        _aplicaciones.Add(aplicacion);
        return aplicacion;
    }
}