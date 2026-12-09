using Microsoft.AspNetCore.Authorization;

namespace SinergyRP.Api.Controladores;

[Authorize]
public abstract class ControladorAutenticado : ControladorApi
{
}

