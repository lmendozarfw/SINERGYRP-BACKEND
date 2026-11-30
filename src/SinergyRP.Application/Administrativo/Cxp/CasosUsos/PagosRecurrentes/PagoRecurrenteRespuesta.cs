namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.PagosRecurrentes;

public sealed record PagoRecurrenteRespuesta(int Id, int? ProveedorId, string Concepto, decimal MontoEstimado, int DiaProgramado, bool Activo);
