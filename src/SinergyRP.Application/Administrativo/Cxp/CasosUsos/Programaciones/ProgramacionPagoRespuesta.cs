using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record ProgramacionPagoRespuesta(
    int Id, string Folio, DateOnly FechaProgramacion, int DiaCorrida, EstadoProgramacionPago Estado, decimal MontoTotal);
