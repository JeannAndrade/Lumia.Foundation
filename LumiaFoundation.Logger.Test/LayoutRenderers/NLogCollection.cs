using NLog;

namespace LumiaFoundation.Logger.Test.LayoutRenderers;

[CollectionDefinition(Name)]
public sealed class NLogCollection : ICollectionFixture<NLogFixture>
{
    public const string Name = "NLog configuration";
}

public sealed class NLogFixture : IDisposable
{
    public void Dispose() => LogManager.Shutdown();
}
