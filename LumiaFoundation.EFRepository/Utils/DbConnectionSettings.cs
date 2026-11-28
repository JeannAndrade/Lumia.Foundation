namespace LumiaFoundation.EFRepository.Utils;

public record DbConnectionSettings(
    string Host,
    string Port,
    string User,
    string Password,
    string Database,
    int MajorVersion,
    int MinorVersion,
    int BuildVersion);
