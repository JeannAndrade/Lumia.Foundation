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

    /// <summary>
    /// Remove todas as palavras que começam com '#' da string original
    /// e devolve as tags (sem o '#') no array de saída.
    /// </summary>
    /// <param name="texto">Texto original, ex.: "Pintura do quarto #Pendente #Atrasado"</param>
    /// <param name="tags">Array de saída com as tags encontradas (sem '#').</param>
    /// <returns>Texto original sem as hashtags.</returns>
    public static string ExtrairHashtags(string texto, out string[] tags)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            tags = [];
            return string.Empty;
        }

        var tagsEncontradas = new List<string>();
        var palavrasRestantes = new List<string>();

        // Quebra por espaços preservando o conteúdo de cada palavra
        var palavras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var palavra in palavras)
        {
            if (palavra.StartsWith('#') && palavra.Length > 1)
            {
                // Remove o '#' e adiciona ao array de tags
                tagsEncontradas.Add(palavra[1..]);
            }
            else
            {
                palavrasRestantes.Add(palavra);
            }
        }

        tags = [.. tagsEncontradas];
        return string.Join(' ', palavrasRestantes);
    }
}
