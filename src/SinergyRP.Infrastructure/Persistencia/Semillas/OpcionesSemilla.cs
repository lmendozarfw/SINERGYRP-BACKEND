namespace SinergyRP.Infrastructure.Persistencia.Semillas;

public sealed class OpcionesSemilla
{
    public const string CON_NOMBRE_SECCION = "Semilla";

    public string OrganizacionCodigo { get; set; } = "DEMO";
    public string OrganizacionNombre { get; set; } = "Organización DEMO";
    public string UsuarioCodigo { get; set; } = "admin";
    public string UsuarioNombre { get; set; } = "Administrador";
    public string UsuarioContrasena { get; set; } = "Admin123!";
    public List<string> Roles { get; set; } = ["DIRECCION", "TESORERIA"];
}
