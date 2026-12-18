using SinergyRP.Domain.Enumeraciones.Administrativo;

public sealed record RegistrarPartidaFacturaDto(
    int NumeroPartida,
    string Concepto,
    decimal Cantidad,
    decimal PrecioUnitario,
    TipoDescuento TipoDescuento,
    decimal Descuento,
    ObjetoImpuesto ObjetoAImpuesto,
    int IdProductoServicioSat,
    int IdUnidadMedidaSat,
    IReadOnlyCollection<PartidaImpuestosDto> Impuestos
);
/*

Se registra una partida,
id	descripcion     	    subtotal
15	Servicio de desarrollo	$1,000

una partida puede tener n impuestos
cada impuesto se guarda por separado:
id	id_partida	    impuesto	tasa	base	importe	es_retencion
1	15	            IVA (002)	16%	    $1,000	$160	false
2	15	            ISR (001)	10%	    $1,000	$100	true

Se hace el calculo del total:
impuestos trasladados se suman.
impuestos retenenidos se restan.

Total = 1000 + 160 - 100 = 1060
*/
public sealed record PartidaImpuestosDto(
    int IdImpuestoSat,
    int IdTipoFactorSat,
    int IdTasaCuotaSat,
    decimal Base,
    decimal Importe
);