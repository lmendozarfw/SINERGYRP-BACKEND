using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Recepciones;

public sealed record PartidaRecepcionSolicitud(int OrdenCompraPartidaId, decimal Cantidad);

public sealed record RegistrarRecepcionSolicitud(
    int OrdenCompraId, string Folio, DateOnly FechaRecepcion, string? ProgramaEntrega, IReadOnlyList<PartidaRecepcionSolicitud> Partidas);

public sealed record RecepcionRespuesta(int Id, int OrdenCompraId, string Folio, DateOnly FechaRecepcion, EstadoOrdenCompra EstadoOrden);

public sealed record RegistrarRecepcionComando(ContextoOperacion Contexto, RegistrarRecepcionSolicitud Solicitud)
    : ISolicitud<Resultado<RecepcionRespuesta>>;

public sealed class RegistrarRecepcionManejador(
    IOrdenCompraRepositorio ordenes,
    IRecepcionCompraRepositorio recepciones,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<RegistrarRecepcionComando, Resultado<RecepcionRespuesta>>
{
    public async Task<Resultado<RecepcionRespuesta>> Ejecutar(RegistrarRecepcionComando solicitud, CancellationToken cancellationToken)
    {
        var datos = solicitud.Solicitud;
        var orden = await ordenes.ObtenerPorIdAsync(datos.OrdenCompraId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (orden is null)
            return Resultado<RecepcionRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.");
        if (orden.Estado != EstadoOrdenCompra.Abierta)
            return Resultado<RecepcionRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "La orden no está abierta.");
        var folio = datos.Folio.Trim();
        if (await recepciones.ExistePorFolioAsync(orden.Id, folio, cancellationToken))
            return Resultado<RecepcionRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una recepción con ese folio en la orden.");

        try
        {
            var recepcion = new RecepcionCompra(orden.Id, folio, datos.FechaRecepcion, datos.ProgramaEntrega, solicitud.Contexto.UsuarioId);
            foreach (var linea in datos.Partidas)
            {
                var partida = orden.Partidas.FirstOrDefault(p => p.Id == linea.OrdenCompraPartidaId);
                if (partida is null)
                    return Resultado<RecepcionRespuesta>.Falla(ErrorOperacion.Validacion, "Una partida no pertenece a la orden.");
                partida.RegistrarRecepcion(linea.Cantidad);
                recepcion.AgregarPartida(partida.Id, linea.Cantidad);
            }
            orden.EvaluarCierre(solicitud.Contexto.UsuarioId);
            recepciones.Agregar(recepcion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Resultado<RecepcionRespuesta>.Ok(new RecepcionRespuesta(recepcion.Id, orden.Id, recepcion.Folio, recepcion.FechaRecepcion, orden.Estado));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Resultado<RecepcionRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }
}
