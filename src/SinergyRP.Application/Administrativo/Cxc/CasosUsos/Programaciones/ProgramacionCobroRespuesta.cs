using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

public sealed record ProgramacionCobroRespuesta(int Id, string Folio, DateOnly FechaProgramacion, EstadoProgramacionCobro Estado, decimal MontoTotal);
