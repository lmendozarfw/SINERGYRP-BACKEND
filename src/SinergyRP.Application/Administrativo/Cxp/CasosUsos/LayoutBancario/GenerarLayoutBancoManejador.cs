using System.Globalization;
using System.Text;
using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.LayoutBancario;

public sealed record LineaLayoutBancoRespuesta(
    int Numero, string Alias, int TipoCuenta, string NumeroCuenta, string? Banco, decimal Importe,
    string MedioPago, string Nombre, string? Rfc, string Descripcion, string? Advertencia);

public sealed record LayoutBancoRespuesta(
    int ProgramacionPagoId, string Folio, string Empresa, string FechaCargo, int TipoCuentaOrigen,
    string? NumeroCuentaOrigen, string Moneda, int NumeroArchivo, decimal Total, int Operaciones,
    string Formato, IReadOnlyList<LineaLayoutBancoRespuesta> Lineas);

public sealed record GenerarLayoutBancoConsulta(
    ContextoOperacion Contexto, int ProgramacionPagoId, int? CuentaOrigenId, int NumeroArchivo, string? Descripcion)
    : ISolicitud<Resultado<LayoutBancoRespuesta>>;

/// <summary>
/// Llena los campos de la hoja Captura de Bajionet. No abre el VBA: el archivo oficial sigue generando el layout con su macro.
/// </summary>
public sealed class GenerarLayoutBancoManejador(
    IProgramacionPagoRepositorio programaciones,
    ICuentaBancariaOrganizacionRepositorio cuentasOrigen,
    IMonedaRepositorio monedas)
    : IManejadorSolicitud<GenerarLayoutBancoConsulta, Resultado<LayoutBancoRespuesta>>
{
    public const string FormatoBajionet = "bajionet-captura-v1";

    public async Task<Resultado<LayoutBancoRespuesta>> Ejecutar(GenerarLayoutBancoConsulta solicitud, CancellationToken cancellationToken)
    {
        if (!solicitud.Contexto.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return Resultado<LayoutBancoRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");
        if (solicitud.NumeroArchivo < 0)
            return Resultado<LayoutBancoRespuesta>.Falla(ErrorOperacion.Validacion, "El número de archivo no puede ser negativo.");

        var programacion = await programaciones.ObtenerConCuentasAsync(solicitud.ProgramacionPagoId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (programacion is null)
            return Resultado<LayoutBancoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        if (programacion.Estado != EstadoProgramacionPago.Autorizada)
            return Resultado<LayoutBancoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "El layout solo se genera de una programación autorizada.");

        var origen = await CuentaOrigen(solicitud, cancellationToken);
        if (origen.Error is not null)
            return Resultado<LayoutBancoRespuesta>.Falla(origen.Error.Value, origen.Detalle!);

        var moneda = origen.Cuenta is null ? "Pesos" : await Moneda(origen.Cuenta, solicitud.Contexto.OrganizacionId, cancellationToken);
        var descripcion = TextoLayoutBancario.Sanear(string.IsNullOrWhiteSpace(solicitud.Descripcion) ? "PAGO FACT" : solicitud.Descripcion, 250);
        var dolares = moneda == "Dólar";
        var lineas = programacion.Detalles.Where(d => d.IncluirEnPago).Select((d, i) => Linea(d, i + 2, descripcion, dolares)).ToList();
        if (lineas.Count == 0)
            return Resultado<LayoutBancoRespuesta>.Falla(ErrorOperacion.Validacion, "La programación no tiene facturas incluidas en el pago.");

        var numeroOrigen = origen.Cuenta is null ? null : origen.Cuenta.NumeroCuenta ?? origen.Cuenta.Clabe;
        var tipoOrigen = numeroOrigen is { Length: 18 } ? 40 : 1;
        return Resultado<LayoutBancoRespuesta>.Ok(new(
            programacion.Id, programacion.Folio, programacion.Organizacion.Nombre.Trim(),
            programacion.FechaProgramacion.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            tipoOrigen, numeroOrigen, moneda, solicitud.NumeroArchivo, lineas.Sum(l => l.Importe), lineas.Count,
            FormatoBajionet, lineas));
    }

    public static string Csv(LayoutBancoRespuesta layout)
    {
        var csv = new StringBuilder();
        csv.AppendLine($"Empresa,{Escapar(layout.Empresa)}");
        csv.AppendLine($"TipoCuentaOrigen,{layout.TipoCuentaOrigen}");
        csv.AppendLine($"CuentaOrigen,{Escapar(layout.NumeroCuentaOrigen)}");
        csv.AppendLine($"FechaCargo,{layout.FechaCargo}");
        csv.AppendLine($"Moneda,{layout.Moneda}");
        csv.AppendLine($"NoArchivo,{layout.NumeroArchivo}");
        csv.AppendLine($"Total,{layout.Total.ToString(CultureInfo.InvariantCulture)}");
        csv.AppendLine("Numero,Alias,TipoCuenta,NoCuenta,Banco,Importe,MedioPago,Nombre,Rfc,Descripcion,Advertencia");
        foreach (var linea in layout.Lineas)
        {
            csv.Append(linea.Numero).Append(',').Append(Escapar(linea.Alias)).Append(',').Append(linea.TipoCuenta).Append(',')
                .Append(Escapar(linea.NumeroCuenta)).Append(',').Append(Escapar(linea.Banco)).Append(',')
                .Append(linea.Importe.ToString(CultureInfo.InvariantCulture)).Append(',').Append(linea.MedioPago).Append(',')
                .Append(Escapar(linea.Nombre)).Append(',').Append(Escapar(linea.Rfc)).Append(',')
                .Append(Escapar(linea.Descripcion)).Append(',').Append(Escapar(linea.Advertencia)).AppendLine();
        }
        return csv.ToString();
    }

    private async Task<(CuentaBancariaOrganizacion? Cuenta, ErrorOperacion? Error, string? Detalle)> CuentaOrigen(
        GenerarLayoutBancoConsulta solicitud, CancellationToken cancellationToken)
    {
        if (solicitud.CuentaOrigenId is int id)
        {
            var cuenta = await cuentasOrigen.ObtenerPorIdAsync(id, solicitud.Contexto.OrganizacionId, cancellationToken);
            return cuenta is { Activo: true }
                ? (cuenta, null, null)
                : (null, ErrorOperacion.NoEncontrado, "La cuenta de origen no existe o no está activa.");
        }

        var principal = (await cuentasOrigen.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .FirstOrDefault(c => c.Activo && c.EsPrincipal);
        return (principal, null, null);
    }

    private async Task<string> Moneda(CuentaBancariaOrganizacion cuenta, int organizacionId, CancellationToken cancellationToken)
    {
        var moneda = await monedas.ObtenerPorIdAsync(cuenta.IdMoneda, organizacionId, cancellationToken);
        var codigo = moneda?.Codigo ?? string.Empty;
        return codigo.Contains("USD", StringComparison.OrdinalIgnoreCase) || codigo.Contains("DOL", StringComparison.OrdinalIgnoreCase)
            ? "Dólar" : "Pesos";
    }

    private static LineaLayoutBancoRespuesta Linea(ProgramacionPagoDetalle detalle, int numero, string descripcion, bool dolares)
    {
        var proveedor = detalle.FacturaProveedor.Proveedor;
        var cuenta = proveedor.CuentasBancarias.Where(c => c.Activo).OrderByDescending(c => c.Clabe != null).FirstOrDefault();
        var clabe = cuenta?.Clabe;
        var esClabe = clabe is { Length: 18 };
        var banco = esClabe ? CatalogoBancosBajio.Etiqueta(clabe) : cuenta is null ? null : CatalogoBancosBajio.EtiquetaBajio;
        var tipo = esClabe ? 40 : 1;
        var numeroCuenta = esClabe ? clabe! : cuenta?.NumeroCuenta ?? string.Empty;
        var mismoBanco = banco?.StartsWith(CatalogoBancosBajio.ClaveBajio, StringComparison.Ordinal) == true;
        var medio = mismoBanco ? "BCO" : dolares ? "SPD" : "SPI";
        var advertencias = new List<string>();
        if (cuenta is null) advertencias.Add("Sin cuenta bancaria activa.");
        else if (!esClabe && string.IsNullOrWhiteSpace(cuenta.NumeroCuenta)) advertencias.Add("Sin CLABE ni número de cuenta.");
        else if (esClabe && banco is null) advertencias.Add("La CLABE no corresponde a un banco del catálogo Bajionet.");
        var alias = TextoLayoutBancario.Sanear(proveedor.Codigo, 15);
        if (alias.Length == 0) advertencias.Add("El código del proveedor no sirve como alias.");
        return new(numero, alias, tipo, numeroCuenta, banco, detalle.MontoProgramado, medio,
            TextoLayoutBancario.Sanear(proveedor.RazonSocial, 40), proveedor.Rfc, descripcion,
            advertencias.Count == 0 ? null : string.Join(' ', advertencias));
    }

    private static string Escapar(string? valor)
    {
        var texto = valor ?? string.Empty;
        return texto.Contains('"') || texto.Contains(',') ? $"\"{texto.Replace("\"", "\"\"")}\"" : texto;
    }
}
