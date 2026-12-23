using System.Net;

namespace GHLearning.HangfireSample.AppTests;

public abstract class EndpointTests<TMarker> where TMarker : class
{
	[Theory]
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/hangfire", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory<TMarker>(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}

public sealed class AppContinueJobTests : EndpointTests<AppContinueJob.Controllers.InfoController>;

public sealed class AppDelayedJobsTests : EndpointTests<AppDelayedJobs.Controllers.InfoController>;

public sealed class AppFireAndForgetJobsTests : EndpointTests<AppFireAndForgetJobs.Controllers.InfoController>;

public sealed class AppOpenTelemetryTests : EndpointTests<AppOpenTelemetry.Controllers.InfoController>;

public sealed class AppRecurringJobsTests : EndpointTests<AppRecurringJobs.Controllers.InfoController>;

public sealed class AppSentryTests : EndpointTests<AppSentry.Controllers.InfoController>;
