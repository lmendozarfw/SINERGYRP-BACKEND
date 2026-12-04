using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public class Pais : EntidadBase
{
    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public string? CodigoMoneda { get; private set; }

    public Pais(string codigo, string nombre, string? codigoMoneda)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        CodigoMoneda = GuardiaDominio.NormalizarString(codigoMoneda, nameof(codigoMoneda));
    }

    public void Actualizar(string codigo, string nombre, string? codigoMoneda)
    {
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        Nombre = GuardiaDominio.NoEsNullOVacio(nombre, nameof(nombre));
        CodigoMoneda = GuardiaDominio.NormalizarString(codigoMoneda, nameof(codigoMoneda));
    }
}