namespace LumiaFoundation.EFRepository.Utils;

public static class DbConnectionHelperFactory
{
    public static DbConnectionHelper BuildDbConnectionHelper(DbConnectionSettings settings) =>
        new(
            host: settings.Host,
            port: settings.Port,
            user: settings.User,
            password: settings.Password,
            database: settings.Database,
            majorVersion: settings.MajorVersion,
            minorVersion: settings.MinorVersion,
            buildVersion: settings.BuildVersion
        );
}
