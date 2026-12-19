using System.Globalization;
using System.Text;

namespace LumiaFoundation.Core.Utils;

public static class TextoHelper
{
    /// <summary>
    /// Normaliza uma frase ou palavra: remove acentos e converte para maiúsculas.
    /// Ex.: "Ótimo" -> "OTIMO", "Computação" -> "COMPUTACAO"
    /// </summary>
    public static string Normalizar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return string.Empty;

        // Decompõe caracteres acentuados em (letra base + diacrítico)
        var decomposto = texto.Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder(decomposto.Length);

        foreach (var c in decomposto)
        {
            // Remove apenas os diacríticos (acentos, cedilha, til, etc.)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        // Remove caracteres que viraram "nonspacing" mas ainda restaram
        // e converte para maiúsculo
        return sb.ToString()
                 .Normalize(NormalizationForm.FormC)
                 .ToUpperInvariant();
    }
}
