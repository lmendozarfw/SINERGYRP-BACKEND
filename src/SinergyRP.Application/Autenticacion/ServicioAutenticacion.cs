using Microsoft.Extensions.Options;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Seguridad;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Application.Autenticacion;

public sealed class ServicioAutenticacion(
    IRepositorioAutenticacion repo,
    IHasheadorDeContrasenas hasheador,
    IGeneradorJWT jwt,
    IGeneradorTokensRenovacion tokens,
    IUnitOfWork uow,
    IOptions<OpcionesJWT> opciones) : IServicioAutenticacion
{
    // Hash falso para igualar tiempos cuando el usuario no existe (evita enumeración de usuarios).
    private static string? _hashFalso;
    private static readonly object _lock = new();

    private string HashFalso()
    {
        if (_hashFalso is null)
            lock (_lock) _hashFalso ??= hasheador.GenerarHash(Guid.NewGuid().ToString());
        return _hashFalso;
    }

    public async Task<ResultadoAuth<RespuestaAutenticacion>> LoginAsync(SolicitudLogin s, CancellationToken ct)
    {
        var codigo = s.Codigo.Trim();
        var usuario = await repo.ObtenerUsuarioPorCodigoAsync(codigo, ct);

        var hash = usuario?.PasswordHash ?? HashFalso();
        var passOk = hasheador.Verificar(s.Contrasena, hash);
        if (usuario is null || !passOk || !usuario.Activo || usuario.FechaEliminacion is not null)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.CredencialesInvalidas);

        var membresias = await repo.ObtenerMembresiasAsync(usuario.Id, ct);
        MembresiaOrganizacion? seleccion;

        if (!string.IsNullOrWhiteSpace(s.OrganizacionCodigo))
        {
            seleccion = membresias.FirstOrDefault(m =>
                m.OrganizacionCodigo.Equals(s.OrganizacionCodigo.Trim(), StringComparison.OrdinalIgnoreCase));
            if (seleccion is null)
                return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.CredencialesInvalidas);
        }
        else if (membresias.Count == 1) seleccion = membresias[0];
        else if (membresias.Count == 0)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.CredencialesInvalidas);
        else
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.OrganizacionRequerida);

        usuario.RegistrarAcceso();
        var respuesta = EmitirSesion(usuario, seleccion);
        await uow.SaveChangesAsync(ct);
        return ResultadoAuth<RespuestaAutenticacion>.Ok(respuesta);
    }

    public async Task<ResultadoAuth<RespuestaAutenticacion>> RenovarAsync(string tokenRenovacion, CancellationToken ct)
    {
        var token = await repo.ObtenerTokenPorHashAsync(tokens.Hashear(tokenRenovacion), ct);
        if (token is null)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.TokenInvalido);

        // Reutilización de un token ya revocado: posible robo -> se cierran todas las sesiones de esa organización.
        if (token.FechaRevocacion is not null)
        {
            await repo.RevocarTokensDeUsuarioAsync(token.UsuarioId, token.OrganizacionId, ct);
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.TokenInvalido);
        }
        if (!token.EstaActivo)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.TokenInvalido);

        var usuario = await repo.ObtenerUsuarioPorIdAsync(token.UsuarioId, ct);
        if (usuario is null || !usuario.Activo || usuario.FechaEliminacion is not null)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.TokenInvalido);

        var membresia = (await repo.ObtenerMembresiasAsync(usuario.Id, ct))
            .FirstOrDefault(m => m.OrganizacionId == token.OrganizacionId);
        if (membresia is null)
            return ResultadoAuth<RespuestaAutenticacion>.Falla(ErrorAutenticacion.TokenInvalido);

        token.Revocar();
        var respuesta = EmitirSesion(usuario, membresia);
        await uow.SaveChangesAsync(ct);
        return ResultadoAuth<RespuestaAutenticacion>.Ok(respuesta);
    }

    public async Task LogoutAsync(string tokenRenovacion, CancellationToken ct)
    {
        var token = await repo.ObtenerTokenPorHashAsync(tokens.Hashear(tokenRenovacion), ct);
        if (token is null) return;
        token.Revocar();
        await uow.SaveChangesAsync(ct);
    }

    public async Task<ResultadoAuth<bool>> CambiarPasswordAsync(int usuarioId, SolicitudCambiarPassword s, CancellationToken ct)
    {
        var usuario = await repo.ObtenerUsuarioPorIdAsync(usuarioId, ct);
        if (usuario is null || !usuario.Activo)
            return ResultadoAuth<bool>.Falla(ErrorAutenticacion.TokenInvalido);
        if (!hasheador.Verificar(s.ContrasenaActual, usuario.PasswordHash) || s.ContrasenaActual == s.ContrasenaNueva)
            return ResultadoAuth<bool>.Falla(ErrorAutenticacion.ContrasenaInvalida);

        usuario.CambiarPassword(hasheador.GenerarHash(s.ContrasenaNueva), usuarioId);
        await uow.SaveChangesAsync(ct);
        await repo.RevocarTokensDeUsuarioAsync(usuarioId, null, ct); // cierra todas las sesiones
        return ResultadoAuth<bool>.Ok(true);
    }

    private RespuestaAutenticacion EmitirSesion(Usuario u, MembresiaOrganizacion m)
    {
        var acceso = jwt.Generate(u.Id, m.OrganizacionId, u.Codigo, roles: m.Roles);
        var plano = tokens.Generar();
        var expira = DateTime.UtcNow.AddDays(opciones.Value.DiasExpiracionTokenRenovacion);
        repo.AgregarToken(new TokenRenovacion(u.Id, m.OrganizacionId, tokens.Hashear(plano), expira));

        return new RespuestaAutenticacion(
            acceso.TokenAcceso, acceso.FechaExpiracion, plano, expira,
            new UsuarioAutenticado(u.Id, u.Codigo, u.Nombre, m.OrganizacionId,
                m.OrganizacionCodigo, m.Roles, u.DebeCambiarPassword));
    }
}