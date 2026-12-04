using Microsoft.Extensions.Configuration;

namespace LumiaFoundation.Core.Utils;

public static class ConfigurationHelper
{
    public static string GetRequired(IConfiguration configuration, string key) =>
        configuration[key] is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException(
                $"A configuração obrigatória '{key}' não foi definida.");

    public static string GetOptional(IConfiguration configuration, string key) =>
        configuration[key] is { Length: > 0 } value
            ? value
            : string.Empty;
}
