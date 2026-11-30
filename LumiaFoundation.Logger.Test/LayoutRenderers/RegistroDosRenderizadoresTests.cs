using System.Diagnostics;
using System.Text.Json;
using LumiaFoundation.Logger;
using LumiaFoundation.Logger.LoggerService;
using NLog;
using NLog.Targets;

namespace LumiaFoundation.Logger.Test.LayoutRenderers;

[Collection(NLogCollection.Name)]
public sealed class RegistroDosRenderizadoresTests
{
    [Fact]
    public void Config_WhenExtensionsApontaParaOLogger_RegistraOsDoisRenderizadores()
    {
        var target = Configurar("${lumia-traceid}|${lumia-ownerid}|${message}");
        var ownerId = Guid.NewGuid();

        using var activity = IniciarActivity().SetTag(ActivityTagNames.OwnerId, ownerId);
        LogManager.GetLogger("teste").Info("mensagem");

        Assert.Equal($"{activity.TraceId.ToHexString()}|{ownerId:D}|mensagem", target.Logs.Single());
    }

    [Fact]
    public void Config_WhenSemActivity_RenderizaCamposVazios()
    {
        var target = Configurar("${lumia-traceid}|${lumia-ownerid}|${message}");

        LogManager.GetLogger("teste").Info("mensagem");

        Assert.Equal("||mensagem", target.Logs.Single());
    }

    [Fact]
    public void Config_WhenJsonLayout_GeraJsonValidoComTraceIdEOwnerId()
    {
        var target = ConfigurarJson();
        var ownerId = Guid.NewGuid();
        using var activity = IniciarActivity().SetTag(ActivityTagNames.OwnerId, ownerId);

        LogManager.GetLogger("teste").Info("mensagem");

        var linha = target.Logs.Single();
        using var json = JsonDocument.Parse(linha);
        Assert.Equal(activity.TraceId.ToHexString(), json.RootElement.GetProperty("traceId").GetString());
        Assert.Equal(ownerId.ToString("D"), json.RootElement.GetProperty("ownerId").GetString());
        Assert.Equal("mensagem", json.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public void Config_WhenLogViaILoggerManager_EscreveTraceIdEOwnerId()
    {
        var path = EscreverConfiguracao("${lumia-traceid}|${lumia-ownerid}|${message}");

        try
        {
            LogManager.Shutdown();
            LoggerManager.LoadConfigurationFromFile(path);
            var ownerId = Guid.NewGuid();
            using var activity = IniciarActivity().SetTag(ActivityTagNames.OwnerId, ownerId);

            new LoggerManager().LogInfo("mensagem");

            var configurado = Assert.IsType<MemoryTarget>(LogManager.Configuration!.FindTargetByName("memoria"));
            Assert.Equal($"{activity.TraceId.ToHexString()}|{ownerId:D}|mensagem", configurado.Logs.Single());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Config_WhenAssemblyNaoCarregavel_FalhaNaConfiguracao()
    {
        var path = EscreverConfiguracao("${lumia-traceid}", "Assembly.Que.Nao.Existe");
        LogManager.ThrowConfigExceptions = true;

        try
        {
            LogManager.Shutdown();
            Assert.NotNull(Record.Exception(() => LoggerManager.LoadConfigurationFromFile(path)));
        }
        finally
        {
            File.Delete(path);
            LogManager.ThrowConfigExceptions = false;
        }
    }

    private static MemoryTarget Configurar(string layout)
    {
        var path = ConfigPath(layout);
        LogManager.Shutdown();
        LoggerManager.LoadConfigurationFromFile(path);
        File.Delete(path);
        return Assert.IsType<MemoryTarget>(LogManager.Configuration!.FindTargetByName("memoria"));
    }

    private static MemoryTarget ConfigurarJson()
    {
        var path = EscreverConfiguracaoJson();
        LogManager.Shutdown();
        LoggerManager.LoadConfigurationFromFile(path);
        File.Delete(path);
        return Assert.IsType<MemoryTarget>(LogManager.Configuration!.FindTargetByName("memoria"));
    }

    private static string ConfigPath(string layout) => EscreverConfiguracao(layout);

    private static string EscreverConfiguracao(string layout, string assembly = "LumiaFoundation.Logger") =>
        Escrever($"""
        <nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
          <extensions><add assembly="{assembly}" /></extensions>
          <targets><target xsi:type="Memory" name="memoria" layout="{layout}" /></targets>
          <rules><logger name="*" minlevel="Info" writeTo="memoria" /></rules>
        </nlog>
        """);

    private static string EscreverConfiguracaoJson() => Escrever("""
        <nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
          <extensions><add assembly="LumiaFoundation.Logger" /></extensions>
          <targets>
            <target xsi:type="Memory" name="memoria">
              <layout xsi:type="JsonLayout">
                <attribute name="traceId" layout="${lumia-traceid}" />
                <attribute name="ownerId" layout="${lumia-ownerid}" />
                <attribute name="message" layout="${message}" />
              </layout>
            </target>
          </targets>
          <rules><logger name="*" minlevel="Info" writeTo="memoria" /></rules>
        </nlog>
        """);

    private static string Escrever(string conteudo)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.nlog.config");
        File.WriteAllText(path, conteudo);
        return path;
    }

    private static Activity IniciarActivity()
    {
        Activity.DefaultIdFormat = ActivityIdFormat.W3C;
        Activity.ForceDefaultIdFormat = true;
        return new Activity("teste").Start();
    }
}
