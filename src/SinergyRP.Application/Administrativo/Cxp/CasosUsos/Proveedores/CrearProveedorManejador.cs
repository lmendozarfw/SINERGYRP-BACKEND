using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearProveedorSolicitud(
    string Codigo, string Rfc, string RazonSocial, string? NombreComercial,
    bool RequiereContrarrecibo, string Moneda, string? Clabe, string? Banco);

public sealed record CrearProveedorComando(ContextoOperacion Contexto, CrearProveedorSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ProveedorRespuesta>>;

public sealed class CrearProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearProveedorComando, ResultadoOperacion<ProveedorRespuesta>>
{
    public async Task<ResultadoOperacion<ProveedorRespuesta>> Ejecutar(CrearProveedorComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var codigo = solicitud.Solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, cancellationToken))
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un proveedor con ese código.");

        try
        {
            var datos = solicitud.Solicitud;
            var proveedor = new Proveedor(ctx.OrganizacionId, codigo, datos.Rfc, datos.RazonSocial, datos.RequiereContrarrecibo, datos.Moneda, ctx.UsuarioId);
            proveedor.DefinirNombreComercial(datos.NombreComercial, ctx.UsuarioId);
            if (!string.IsNullOrWhiteSpace(datos.Clabe) || !string.IsNullOrWhiteSpace(datos.Banco))
                proveedor.DefinirCuentaBancaria(datos.Clabe, datos.Banco, ctx.UsuarioId);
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
            proveedor.RequiereContrarrecibo, proveedor.Clabe, proveedor.Banco, proveedor.Moneda, proveedor.Activo);
}
