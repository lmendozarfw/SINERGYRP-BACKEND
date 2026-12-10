using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Conceptos;

public sealed record ConceptoMovimientoCxcRespuesta(
    int Id,
    string Codigo,
    string Nombre,
    string? Descripcion,
    TipoConceptoMovimientoCxc Tipo,
    NaturalezaMovimientoCxc Naturaleza,
    bool AfectaSaldoCliente,
    bool AfectaSaldoProveedor,
    bool GeneraComplementoPago,
    bool RequiereDocumentoOrigen,
    string? CuentaContable,
    bool Activo);

public sealed record ConceptoMovimientoCxcSelectorRespuesta(int Id, string Codigo, string Nombre, TipoConceptoMovimientoCxc Tipo, NaturalezaMovimientoCxc Naturaleza);

public static class ConceptoMovimientoCxcMapa
{
    public static ConceptoMovimientoCxcRespuesta Desde(ConceptoMovimientoCxc c) =>
        new(c.Id, c.Codigo, c.Nombre, c.Descripcion, (TipoConceptoMovimientoCxc)c.Tipo, (NaturalezaMovimientoCxc)c.Naturaleza,
            c.AfectaSaldoCliente, c.AfectaSaldoProveedor, c.GeneraComplementoPago, c.RequiereDocumentoOrigen, c.CuentaContable, c.Activo);

    public static ConceptoMovimientoCxcSelectorRespuesta Selector(ConceptoMovimientoCxc c) =>
        new(c.Id, c.Codigo, c.Nombre, (TipoConceptoMovimientoCxc)c.Tipo, (NaturalezaMovimientoCxc)c.Naturaleza);
}
