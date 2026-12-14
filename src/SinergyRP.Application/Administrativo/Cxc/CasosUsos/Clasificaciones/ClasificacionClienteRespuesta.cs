using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record ClasificacionClienteRespuesta(int Id, string Codigo, string Descripcion, bool Activo);

public sealed record ClasificacionClienteSelectorRespuesta(int Id, string Codigo, string Descripcion);

public static class ClasificacionClienteMapa
{
    public static ClasificacionClienteRespuesta Desde(ClasificacionCliente c) => new(c.Id, c.Codigo, c.Descripcion, c.Activo);

    public static ClasificacionClienteSelectorRespuesta Selector(ClasificacionCliente c) => new(c.Id, c.Codigo, c.Descripcion);
}
