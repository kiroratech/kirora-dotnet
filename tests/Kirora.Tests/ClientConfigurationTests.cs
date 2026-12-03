using System.Net;
using Kirora.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using static Kirora.Tests.CoreContractTests;

namespace Kirora.Tests;

/// <summary>Tests that read or change process environment variables never run alongside other tests.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class EnvironmentCollection
{
    public const string Name = "Process environment";
}

[Collection(EnvironmentCollection.Name)]
public sealed class ClientConfigurationTests
{
    [Fact]
    public async Task ReadsApiKeyAndBaseAddressFromEnvironment()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", " env-only-placeholder "), ("KIRORA_BASE_URL", "http://127.0.0.1:5005"));
        HttpRequestMessage? sent = null;
        using var http = new HttpClient(new Handler((request, _) => { sent = request; return Task.FromResult(Success(Fixture("getMe"))); }));
        await new KiroraClient(http, new KiroraOptions()).GetMeAsync();
        Assert.Equal("env-only-placeholder", sent!.Headers.Authorization!.Parameter);
        Assert.Equal("http://127.0.0.1:5005/v1/me", sent.RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task ExplicitSettingsTakePrecedenceOverEnvironment()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", "env-key-placeholder"), ("KIRORA_BASE_URL", "https://ignored.example"));
        HttpRequestMessage? sent = null;
        using var http = new HttpClient(new Handler((request, _) => { sent = request; return Task.FromResult(Success(Fixture("getMe"))); }));
        await new KiroraClient(http, new KiroraOptions { ApiKey = "explicit-placeholder", BaseAddress = new Uri("https://api.kirora.io") }).GetMeAsync();
        Assert.Equal("explicit-placeholder", sent!.Headers.Authorization!.Parameter);
        Assert.Equal("https://api.kirora.io/v1/me", sent.RequestUri!.AbsoluteUri);
    }

    [Fact]
    public void MissingApiKeyNamesTheEnvironmentVariable()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", null), ("KIRORA_BASE_URL", null));
        var error = Assert.Throws<ArgumentException>(() => new KiroraClient());
        Assert.Contains("KIRORA_API_KEY", error.Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => new KiroraClient(new HttpClient(), new KiroraOptions { ApiKey = "" }));
    }

    [Fact]
    public void ExplicitEmptyApiKeyIsAnErrorEvenWhenEnvironmentHasOne()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", "env-key-placeholder"), ("KIRORA_BASE_URL", null));
        Assert.Throws<ArgumentException>(() => new KiroraClient(""));
        Assert.Throws<ArgumentException>(() => new KiroraClient(new KiroraOptions { ApiKey = " " }));
        Assert.Throws<ArgumentNullException>(() => new KiroraOptions { ApiKey = null! });
        Assert.Throws<ArgumentNullException>(() => new KiroraOptions { BaseAddress = null! });
    }

    [Theory]
    [InlineData("https://api.kirora.io/v1")]
    [InlineData("not a url")]
    [InlineData("http://api.kirora.io")]
    public void InvalidEnvironmentBaseAddressIsRejected(string value)
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", null), ("KIRORA_BASE_URL", value));
        var error = Assert.Throws<ArgumentException>(() => new KiroraClient("test-only-placeholder"));
        Assert.Contains("KIRORA_BASE_URL", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ConvenienceConstructorsValidateWithoutSendingRequests()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", null), ("KIRORA_BASE_URL", null));
        Assert.NotNull(new KiroraClient("test-only-placeholder").Contacts);
        Assert.NotNull(new KiroraClient(new KiroraOptions { ApiKey = "test-only-placeholder" }).ForWorkspace("tenant-1"));
        Assert.Throws<ArgumentNullException>(() => new KiroraClient((string)null!));
    }

    [Fact]
    public void DependencyInjectionReportsWhichSettingIsInvalid()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", null), ("KIRORA_BASE_URL", null));
        var services = new ServiceCollection();
        services.AddKirora(_ => { });
        using var provider = services.BuildServiceProvider();
        var error = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<KiroraClient>());
        Assert.Contains("KIRORA_API_KEY", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DependencyInjectionWithoutArgumentsUsesEnvironmentAndRegistersSingleton()
    {
        using var environment = new EnvironmentScope(("KIRORA_API_KEY", "env-only-placeholder"), ("KIRORA_BASE_URL", null));
        var services = new ServiceCollection();
        services.AddKirora().ConfigurePrimaryHttpMessageHandler(() => new Handler((_, _) => Task.FromResult(Success(Fixture("getMe")))));
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<KiroraClient>();
        Assert.Same(client, provider.GetRequiredService<KiroraClient>());
        Assert.NotNull((await client.GetMeAsync()).Workspace);
    }

    [Fact]
    public async Task PerCallMaxRetriesOverridesClientDefault()
    {
        var handler = new Handler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("{}") }));
        using var http = new HttpClient(handler);
        var client = new KiroraClient(http, Options(3));
        await Assert.ThrowsAsync<KiroraApiException>(() => client.Lists.ListAsync(options: new KiroraRequestOptions { MaxRetries = 0 }));
        Assert.Equal(1, handler.Calls);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.Lists.ListAsync(options: new KiroraRequestOptions { MaxRetries = 11 }));
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task PerCallRequestTimeoutOverridesClientDefault()
    {
        using var http = new HttpClient(new Handler(async (_, token) => { await Task.Delay(TimeSpan.FromSeconds(30), token); return new HttpResponseMessage(HttpStatusCode.OK); }));
        var client = new KiroraClient(http, Options());
        var started = System.Diagnostics.Stopwatch.StartNew();
        await Assert.ThrowsAsync<KiroraTimeoutException>(() => client.Lists.ListAsync(options: new KiroraRequestOptions { RequestTimeout = TimeSpan.FromMilliseconds(50) }));
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void AllSdkFailuresShareOneBaseType()
    {
        Assert.True(typeof(KiroraException).IsAssignableFrom(typeof(KiroraApiException)));
        Assert.True(typeof(KiroraException).IsAssignableFrom(typeof(KiroraTransportException)));
        Assert.True(typeof(KiroraException).IsAssignableFrom(typeof(KiroraInvalidResponseException)));
    }

    private sealed class EnvironmentScope : IDisposable
    {
        private readonly (string Name, string? Value)[] _previous;

        public EnvironmentScope(params (string Name, string? Value)[] values)
        {
            _previous = values.Select(v => (v.Name, Environment.GetEnvironmentVariable(v.Name))).ToArray();
            foreach (var (name, value) in values) Environment.SetEnvironmentVariable(name, value);
        }

        public void Dispose()
        {
            foreach (var (name, value) in _previous) Environment.SetEnvironmentVariable(name, value);
        }
    }
}
