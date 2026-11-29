using System.Net;
using LumiaFoundation.AspNetCore.Commons.Extensions;
using LumiaFoundation.AspNetCore.HealthChecks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace LumiaFoundation.AspNetCore.Test.Commons.Extensions;

public class HealthCheckEndpointExtensionsTests
{
    [Fact]
    public async Task Live_WhenReadyCheckIsUnhealthy_StillReturnsOk()
    {
        using var host = await StartHostAsync(c => c.AddCheck("banco", () => HealthCheckResult.Unhealthy("falha"), tags: [LumiaHealthCheckTags.Ready]));
        var response = await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Live);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Ready_WhenReadyChecksAreHealthy_ReturnsOk()
    {
        using var host = await StartHostAsync(c => c.AddCheck("banco", () => HealthCheckResult.Healthy(), tags: [LumiaHealthCheckTags.Ready]));
        var response = await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Ready);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Ready_WhenReadyCheckIsUnhealthy_ReturnsServiceUnavailableWithoutDetails()
    {
        using var host = await StartHostAsync(c => c.AddCheck("banco", () => HealthCheckResult.Unhealthy("detalhe interno"), tags: [LumiaHealthCheckTags.Ready]));
        var response = await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Ready);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", body);
        Assert.DoesNotContain("detalhe interno", body);
        Assert.DoesNotContain("banco", body);
    }

    [Fact]
    public async Task Ready_WhenUnhealthyCheckHasNoReadyTag_IgnoresIt()
    {
        using var host = await StartHostAsync(c => c.AddCheck("outra", () => HealthCheckResult.Unhealthy("falha")));
        Assert.Equal(HttpStatusCode.OK, (await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Ready)).StatusCode);
    }

    [Theory]
    [InlineData(LumiaHealthCheckPaths.Live)]
    [InlineData(LumiaHealthCheckPaths.Ready)]
    public async Task Endpoints_WhenAuthorizationRequiresAuthenticatedUser_AreStillAnonymous(string path)
    {
        using var host = await StartHostAsync(c => c.AddCheck("banco", () => HealthCheckResult.Healthy(), tags: [LumiaHealthCheckTags.Ready]), true);
        Assert.Equal(HttpStatusCode.OK, (await host.GetTestClient().GetAsync(path)).StatusCode);
    }

    [Fact]
    public void MapLumiaHealthChecks_WhenEndpointsIsNull_ThrowsArgumentNullException()
    {
        IEndpointRouteBuilder endpoints = null!;
        Assert.Throws<ArgumentNullException>(() => endpoints.MapLumiaHealthChecks());
    }

    [Fact]
    public void Constants_ExposeTheContractUsedByOrchestrators()
    {
        Assert.Equal("/health/live", LumiaHealthCheckPaths.Live);
        Assert.Equal("/health/ready", LumiaHealthCheckPaths.Ready);
        Assert.Equal("ready", LumiaHealthCheckTags.Ready);
    }

    [Fact]
    public async Task Ready_WhenReadyCheckIsDegraded_ReturnsOkWithDegradedBody()
    {
        using var host = await StartHostAsync(c => c.AddCheck("banco", () => HealthCheckResult.Degraded(), tags: [LumiaHealthCheckTags.Ready]));
        var response = await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Ready);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Degraded", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Live_WhenReadyCheckExists_DoesNotExecuteCheck()
    {
        var executions = 0;
        using var host = await StartHostAsync(c => c.AddCheck("contagem", () => { executions++; return HealthCheckResult.Healthy(); }, tags: [LumiaHealthCheckTags.Ready]));
        await host.GetTestClient().GetAsync(LumiaHealthCheckPaths.Live);
        Assert.Equal(0, executions);
    }

    [Fact]
    public async Task Responses_WhenAnyEndpoint_HaveTextPlainContentType()
    {
        using var host = await StartHostAsync(_ => { });
        var client = host.GetTestClient();
        Assert.StartsWith("text/plain", (await client.GetAsync(LumiaHealthCheckPaths.Live)).Content.Headers.ContentType!.ToString());
        Assert.StartsWith("text/plain", (await client.GetAsync(LumiaHealthCheckPaths.Ready)).Content.Headers.ContentType!.ToString());
    }

    [Fact]
    public async Task Endpoints_WhenOtherHealthPath_ReturnsNotFound()
    {
        using var host = await StartHostAsync(_ => { });
        Assert.Equal(HttpStatusCode.NotFound, (await host.GetTestClient().GetAsync("/health")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.GetTestClient().GetAsync("/health/outra")).StatusCode);
    }

    private static Task<IHost> StartHostAsync(Action<IHealthChecksBuilder> configureChecks, bool requireAuthenticatedUser = false) =>
        new HostBuilder().ConfigureWebHost(web => web.UseTestServer().ConfigureServices(services =>
        {
            services.AddRouting();
            services.AddAuthorization(options => { if (requireAuthenticatedUser) options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build(); });
            configureChecks(services.AddHealthChecks());
        }).Configure(app =>
        {
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapLumiaHealthChecks());
        })).StartAsync();
}
