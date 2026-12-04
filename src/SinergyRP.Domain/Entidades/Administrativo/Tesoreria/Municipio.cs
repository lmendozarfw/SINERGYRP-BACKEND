using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public class Municipio : EntidadBase
{
    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public int IdEstado { get; private set; }

    public Estado Estado { get; private set; } = null!;

    public Municipio(string codigo, string nombre, int idEstado)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        IdEstado = GuardiaDominio.IdNumerico(idEstado, nameof(idEstado));
    }

    public void Actualizar(string codigo, string nombre, int idEstado)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        IdEstado = GuardiaDominio.IdNumerico(idEstado, nameof(idEstado));
    }
}