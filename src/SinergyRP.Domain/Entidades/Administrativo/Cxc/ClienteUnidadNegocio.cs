using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class ClienteUnidadNegocio : EntidadBase
{
    public int ClienteId { get; private set; }
    public int UnidadNegocioId { get; private set; }
    public bool EsPrincipal { get; private set; }
    public DateOnly? FechaInicio { get; private set; }
    public DateOnly? FechaFin { get; private set; }

    public Cliente Cliente { get; private set; } = null!;
    public UnidadNegocio UnidadNegocio { get; private set; } = null!;

    public ClienteUnidadNegocio(
        int clienteId,
        int unidadNegocioId,
        bool esPrincipal = false,
        DateOnly? fechaInicio = null,
        DateOnly? fechaFin = null)
    {
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        UnidadNegocioId = GuardiaDominio.MayorACero(unidadNegocioId, nameof(unidadNegocioId));
        EsPrincipal = esPrincipal;
        FechaInicio = GuardiaDominio.NormalizarDateOnly(fechaInicio, nameof(fechaInicio));
        FechaFin = GuardiaDominio.NormalizarDateOnly(fechaFin, nameof(fechaFin));

        if (FechaInicio is not null && FechaFin is not null && FechaInicio > FechaFin)
        {
            throw new ExcepcionDominio("La fecha de inicio no puede ser mayor a la fecha de fin.", TipoErrorDominio.Validacion, nameof(fechaInicio));
        }
    }
}
