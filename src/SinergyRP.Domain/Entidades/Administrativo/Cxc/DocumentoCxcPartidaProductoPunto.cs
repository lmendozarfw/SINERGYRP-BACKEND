using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class DocumentoCxcPartidaProductoPunto : EntidadBase
{
    public int IdUnidadNegocio {get; private set;}
    public int IdDocumentoCxcPartida {get; private set;}
    public int IdArticulo {get; private set;} // Se debera ligar con la tabla de productos/articulos cuando exista
    public int Punto {get; private set;}

    public DocumentoCxcPartidaProductoPunto(int idUnidadNegocio, int idDocumentoCxcPartida, int idArticulo, int punto)
    {
        IdUnidadNegocio = GuardiaDominio.IdNumerico(idUnidadNegocio, nameof(idUnidadNegocio));
        IdDocumentoCxcPartida = GuardiaDominio.IdNumerico(idDocumentoCxcPartida, nameof(idDocumentoCxcPartida));
        IdArticulo = GuardiaDominio.IdNumerico(idArticulo, nameof(idArticulo));
        Punto = GuardiaDominio.MayorACero(punto, nameof(punto));
    }
}