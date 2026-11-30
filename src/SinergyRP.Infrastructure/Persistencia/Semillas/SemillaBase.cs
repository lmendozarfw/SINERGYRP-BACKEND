using Microsoft.Extensions.Logging;

namespace SinergyRP.Infrastructure.Persistencia.Semillas;

public sealed class SemillaBase(
    IEnumerable<ISemilla> semillas,
    ILogger<SemillaBase> logger
    )
{
    public async Task SembrarAsync(CancellationToken ct = default)
    {
        
        foreach (var semilla in semillas)
        {
            await semilla.SembrarAsync(ct);
        }

        logger.LogInformation("Seeders ejecutados correctamente.");
    }
}
