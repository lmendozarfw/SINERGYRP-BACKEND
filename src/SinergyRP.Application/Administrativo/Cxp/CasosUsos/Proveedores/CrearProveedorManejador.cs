using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearProveedorSolicitud(
    string Codigo, string Rfc, string RazonSocial, string? NombreComercial,
    int RegimenFiscalId, int? MonedaPredeterminadaId, bool EsPagoContrarrecibo, int? MonedaCuentaId, string? Clabe, string? Banco);

public sealed record CrearProveedorComando(ContextoOperacion Contexto, CrearProveedorSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ProveedorRespuesta>>;

public sealed class CrearProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearProveedorComando, ResultadoOperacion<ProveedorRespuesta>>
{
    public async Task<ResultadoOperacion<ProveedorRespuesta>> Ejecutar(CrearProveedorComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var codigo = datos.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, cancellationToken))
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un proveedor con ese código.");

        try
        {
            var proveedor = new Proveedor(
                organizacionId: ctx.OrganizacionId,
                codigo: codigo,
                razonSocial: datos.RazonSocial,
                regimenFiscalId: datos.RegimenFiscalId,
                creadoPorId: ctx.UsuarioId,
                rfc: datos.Rfc,
                nombreComercial: datos.NombreComercial,
                monedaPredeterminadaId: datos.MonedaPredeterminadaId,
                esPagoContrarrecibo: datos.EsPagoContrarrecibo);

            if (!string.IsNullOrWhiteSpace(datos.Banco))
            {
                if (datos.MonedaCuentaId is not int monedaCuentaId)
                    return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "La cuenta bancaria requiere moneda.");
                proveedor.AgregarCuentaBancaria(datos.Banco, monedaCuentaId, datos.Clabe, ctx.UsuarioId);
            }

            repositorio.Agregar(proveedor);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<ProveedorRespuesta>.Ok(Mapa(proveedor));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static ProveedorRespuesta Mapa(Proveedor proveedor) =>
         new(proveedor.Id, proveedor.Codigo, proveedor.Rfc, proveedor.RazonSocial, proveedor.NombreComercial,
            proveedor.EsPagoContrarrecibo, proveedor.RegimenFiscalId, proveedor.DiasCredito,
            proveedor.MonedaPredeterminadaId, proveedor.Activo);
}
