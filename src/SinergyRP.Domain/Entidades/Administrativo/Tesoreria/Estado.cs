using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public class Estado : EntidadBase
{
    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public int IdPais { get; private set; }

    public Pais Pais { get; private set; } = null!;

    public Estado(string codigo, string nombre, int idPais)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        IdPais = GuardiaDominio.IdNumerico(idPais, nameof(idPais));
    }

    public void Actualizar(string codigo, string nombre, int idPais)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        IdPais = GuardiaDominio.IdNumerico(idPais, nameof(idPais));
    }
}