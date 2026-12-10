using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ActualizarProveedorSolicitud(
    string Codigo, string? Rfc, string RazonSocial, string? NombreComercial, string? TipoPersona,
    string? IdentificadorFiscalExtranjero, int RegimenFiscalId, string? CuentaContable, int DiasCredito,
    decimal? LimiteCredito, int? MonedaPredeterminadaId, int? FormaPagoPredeterminadaId, int? MetodoPagoPredeterminadoId,
    bool EsPagoContrarrecibo, string? Observaciones);

public sealed record ActualizarProveedorComando(ContextoOperacion Contexto, int Id, ActualizarProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<ProveedorDetalleRespuesta>>;

public sealed class ActualizarProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarProveedorComando, Resultado<ProveedorDetalleRespuesta>>
{
    public async Task<Resultado<ProveedorDetalleRespuesta>> Ejecutar(ActualizarProveedorComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.Id, ctx.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var codigo = datos.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, proveedor.Id, cancellationToken))
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un proveedor con ese código.");

        var referencia = await ProveedorReferencias.Cabecera(repositorio, ctx.OrganizacionId, datos.RegimenFiscalId, datos.MonedaPredeterminadaId, datos.FormaPagoPredeterminadaId, datos.MetodoPagoPredeterminadoId, cancellationToken);
        if (referencia is not null)
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.Validacion, referencia);

        proveedor.Actualizar(codigo, datos.RazonSocial, datos.RegimenFiscalId, ctx.UsuarioId, datos.Rfc, datos.NombreComercial,
            datos.TipoPersona, datos.IdentificadorFiscalExtranjero, datos.CuentaContable, datos.DiasCredito, datos.LimiteCredito,
            datos.MonedaPredeterminadaId, datos.FormaPagoPredeterminadaId, datos.MetodoPagoPredeterminadoId,
            datos.EsPagoContrarrecibo, datos.Observaciones);
        await repositorio.ActualizarAsync(proveedor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ProveedorDetalleRespuesta>.Ok(ProveedorMapa.Detalle(proveedor));
    }
}
