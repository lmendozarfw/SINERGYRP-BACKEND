namespace SinergyRP.Application.Decoradores.Seguridad;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class RequierePermisosAttribute: Attribute
{
    public IReadOnlyList<string> Permisos { get; }

    public RequierePermisosAttribute(params string[] permisos)
    {
        Permisos = permisos;
    }
}

// Forma de decorar clases
// [RequierePermisos("Permiso1", "Permiso2")]