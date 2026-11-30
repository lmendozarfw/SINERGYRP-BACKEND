using SinergyRP.Domain.Excepciones;

namespace SinergyRP.Domain.Guardias;

public static class GuardiaDominio
{
    public static string NoEsNullOVacio(string? valor, string nombreParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ExcepcionDominio($"La propiedad {nombreParametro} es requerida.", TipoErrorDominio.Validacion, nombreParametro);

        return valor.Trim();
    }

    public static string? NormalizarString(string? valor, string nombreParametro)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }

    public static int? NormalizarIdOpcional(int? valor, string nombreParametro)
    {
        if (valor is null or <= 0)
        {
            return null;
        }
        return IdNumerico(valor, nombreParametro);
    }

    public static DateOnly? NormalizarDateOnly(DateOnly? valor, string nombreParametro)
    {
        if (valor is null)
        {
            return null;
        }
        if (valor.Value == DateOnly.MinValue)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no es una fecha válida.", TipoErrorDominio.Validacion, nombreParametro);
        }

        return valor.Value;
    }

    public static DateOnly NormalizarDateOnly(DateOnly valor, string nombreParametro)
    {
        if (valor == DateOnly.MinValue)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no es una fecha válida.", TipoErrorDominio.Validacion, nombreParametro);
        }

        return valor;
    }

    public static int MayorACero(int valor, string nombreParametro)
    {
        if (valor <= 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} debe ser mayor a cero.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    public static decimal MayorACero(decimal valor, string nombreParametro)
    {
        if (valor <= 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} debe ser mayor a cero.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    public static int IdNumerico(int valor, string nombreParametro)
    {
        if (valor < 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} debe ser un identificador válido.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    public static int? IdNumerico(int? valor, string nombreParametro)
    {
        if (valor is null)
        {
            return null;
        }
        if (valor < 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} debe ser un identificador válido.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    public static TEnum EstaEnEnum<TEnum>(TEnum valor, string nombreParametro) where TEnum : struct, Enum
    {
        var isValid = Enum.IsDefined(typeof(TEnum), valor);
        if (!isValid)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no es un valor aceptado.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    public static DateTime DateTimeNoPredeterminada(DateTime valor, string nombreParametro)
    {
        if (valor == default)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} es requerida.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }
}