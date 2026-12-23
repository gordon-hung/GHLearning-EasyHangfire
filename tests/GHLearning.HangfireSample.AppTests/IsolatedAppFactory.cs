using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Hangfire's current storage, Serilog and Sentry are shared by the whole process.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace GHLearning.HangfireSample.AppTests;

/// <summary>
/// Hosts the startup pipeline of the app that contains <typeparamref name="TMarker"/> in memory. Jobs live in the
/// in-memory storage, Serilog only writes to the console, and Sentry and the OpenTelemetry exporters are off.
/// </summary>
public sealed class IsolatedAppFactory<TMarker>(string environment = "Development", bool runJobs = false) : WebApplicationFactory<TMarker>
	where TMarker : class
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("OTEL_SDK_DISABLED", "true")
			.UseSetting("Sentry:Dsn", string.Empty)
			.UseSetting("Serilog:WriteTo:0:Name", "Console")
			.UseSetting("Serilog:WriteTo:1:Name", "Console")
			.ConfigureTestServices(services =>
			{
				foreach (var descriptor in services
					.Where(x => !runJobs && x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name?.StartsWith("Hangfire", StringComparison.Ordinal) == true)
					.ToArray())
				{
					services.Remove(descriptor);
				}
			});
}
