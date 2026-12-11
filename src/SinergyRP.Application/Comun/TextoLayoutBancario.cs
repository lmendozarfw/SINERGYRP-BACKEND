using System.Globalization;
using System.Text;

namespace SinergyRP.Application.Comun;

/// <summary>Deja un texto aceptable para el layout de Bajionet: sin acentos, ñ ni $, /, -, punto o coma.</summary>
public static class TextoLayoutBancario
{
    public static string Sanear(string? valor, int maximo)
    {
        if (string.IsNullOrWhiteSpace(valor) || maximo <= 0)
            return string.Empty;

        var limpio = new StringBuilder(valor.Length);
        foreach (var caracter in valor.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caracter) == UnicodeCategory.NonSpacingMark)
                continue;
            if (caracter is 'ñ' or 'Ñ' or '$' or '/' or '-' or '.' or ',')
                continue;
            limpio.Append(char.IsLetterOrDigit(caracter) || caracter == ' ' ? caracter : ' ');
        }

        var texto = string.Join(' ', limpio.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return texto.Length <= maximo ? texto : texto[..maximo].TrimEnd();
    }
}
