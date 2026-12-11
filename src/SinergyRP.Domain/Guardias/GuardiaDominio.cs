using System.Text.RegularExpressions;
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

    public static string? Clabe(string? valor, string nombreParametro)
    {
        var clabe = NormalizarString(valor, nombreParametro);
        if (clabe is null)
            return null;
        if (!Regex.IsMatch(clabe, @"^\d{18}$"))
            throw new ExcepcionDominio("La CLABE debe tener 18 dígitos.", TipoErrorDominio.Validacion, nombreParametro);
        return clabe;
    }

    public static string? LongitudMaxima(string? valor, int maximo, string nombreParametro)
    {
        if (valor is null)
            return null;
        if (valor.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombreParametro);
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