using Hangfire;
using Hangfire.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace GHLearning.HangfireSample.AppTests;

public sealed class JobTests
{
	[Fact]
	public void AppRecurringJobs_Registers_Each_Interval()
		=> AssertRecurring<AppRecurringJobs.Controllers.InfoController>(
			("PerHourJobHandler", "0 0 */1 * * *"),
			("PerMinuteJobHandler", "0 */1 * * * *"),
			("PerSecondJobHandler", "*/1 * * * * *"));

	[Fact]
	public void AppOpenTelemetry_Registers_Each_Interval()
		=> AssertRecurring<AppOpenTelemetry.Controllers.InfoController>(
			("PerHourJobHandler", "0 0 */1 * * *"),
			("PerMinuteJobHandler", "0 */1 * * * *"),
			("PerSecondJobHandler", "*/1 * * * * *"));

	[Fact]
	public void AppSentry_Registers_Minute_Job()
		=> AssertRecurring<AppSentry.Controllers.InfoController>(("PerMinuteJobHandler", "0 */1 * * * *"));

	[Fact]
	public void AppAuthorization_Registers_Minute_Job()
		=> AssertRecurring<AppAuthorization.Controllers.LoginController>(("PerMinuteJobHandler", "0 */1 * * * *"));

	[Fact]
	public void AppDelayedJobs_Schedules_One_Job()
	{
		using var factory = new IsolatedAppFactory<AppDelayedJobs.Controllers.InfoController>();

		var job = Assert.Single(Storage(factory.Services).GetMonitoringApi().ScheduledJobs(0, 10)).Value;

		Assert.Equal(typeof(AppDelayedJobs.JobHandlers.ScheduleHandler), job.Job.Type);
	}

	[Fact]
	public void AppContinueJob_Continues_After_First_Job()
	{
		using var factory = new IsolatedAppFactory<AppContinueJob.Controllers.InfoController>();
		var api = Storage(factory.Services).GetMonitoringApi();

		var first = Assert.Single(api.EnqueuedJobs("default", 0, 10));

		Assert.Equal(typeof(AppContinueJob.JobHandlers.EnqueueHandler), first.Value.Job.Type);
		Assert.Contains("Continuations", api.JobDetails(first.Key).Properties.Keys);
	}

	[Fact]
	public async Task AppFireAndForgetJobs_Executes_Job_Once()
	{
		using var factory = new IsolatedAppFactory<AppFireAndForgetJobs.Controllers.InfoController>(runJobs: true);
		var api = Storage(factory.Services).GetMonitoringApi();

		using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
		while (api.SucceededListCount() == 0)
		{
			await Task.Delay(50, cts.Token);
		}

		Assert.Equal(typeof(AppFireAndForgetJobs.JobHandlers.EnqueueHandler), Assert.Single(api.SucceededJobs(0, 10)).Value.Job.Type);
	}

	[Fact]
	public async Task Handlers_Log_Time_And_Count()
		=> await Task.WhenAll(
			AssertLogsAsync<AppAuthorization.JobHandlers.PerMinuteJobHandler>(x => new AppAuthorization.JobHandlers.PerMinuteJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppContinueJob.JobHandlers.ContinueJobWithHandler>(x => new AppContinueJob.JobHandlers.ContinueJobWithHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppDelayedJobs.JobHandlers.ScheduleHandler>(x => new AppDelayedJobs.JobHandlers.ScheduleHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppFireAndForgetJobs.JobHandlers.EnqueueHandler>(x => new AppFireAndForgetJobs.JobHandlers.EnqueueHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppOpenTelemetry.JobHandlers.PerHourJobHandler>(x => new AppOpenTelemetry.JobHandlers.PerHourJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppOpenTelemetry.JobHandlers.PerMinuteJobHandler>(x => new AppOpenTelemetry.JobHandlers.PerMinuteJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppOpenTelemetry.JobHandlers.PerSecondJobHandler>(x => new AppOpenTelemetry.JobHandlers.PerSecondJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppRecurringJobs.JobHandlers.PerHourJobHandler>(x => new AppRecurringJobs.JobHandlers.PerHourJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppRecurringJobs.JobHandlers.PerMinuteJobHandler>(x => new AppRecurringJobs.JobHandlers.PerMinuteJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppRecurringJobs.JobHandlers.PerSecondJobHandler>(x => new AppRecurringJobs.JobHandlers.PerSecondJobHandler(x, TimeProvider.System).ExecuteAsync),
			AssertLogsAsync<AppSentry.JobHandlers.PerMinuteJobHandler>(x => new AppSentry.JobHandlers.PerMinuteJobHandler(x, TimeProvider.System).ExecuteAsync));

	[Fact]
	public void AppContinueJob_First_Job_Logs_And_Keeps_Working()
	{
		var logger = new RecordingLogger<AppContinueJob.JobHandlers.EnqueueHandler>();

		// It simulates thirty seconds of work, which the test does not wait for.
		var execution = new AppContinueJob.JobHandlers.EnqueueHandler(logger, TimeProvider.System).ExecuteAsync();

		Assert.False(execution.IsCompleted);
		Assert.EndsWith("Count:1", Assert.Single(logger.Messages));
	}

	[Theory]
	[InlineData("/api/info", true)]
	[InlineData("/hangfire", false)]
	[InlineData("/live", false)]
	[InlineData("/metrics", false)]
	[InlineData("/app.js", false)]
	public void AppOpenTelemetry_Only_Traces_Business_Requests(string path, bool expected)
	{
		using var factory = new IsolatedAppFactory<AppOpenTelemetry.Controllers.InfoController>();
		var options = factory.Services.GetRequiredService<IOptionsMonitor<AspNetCoreTraceInstrumentationOptions>>().CurrentValue;
		var context = new DefaultHttpContext();
		context.Request.Path = path;

		Assert.Equal(expected, options.Filter!(context));
	}

	[Fact]
	public void AppOpenTelemetry_Telemetry_Is_Not_Exported()
	{
		using var factory = new IsolatedAppFactory<AppOpenTelemetry.Controllers.InfoController>();

		Assert.All(
			[
				factory.Services.GetRequiredService<TracerProvider>(),
				factory.Services.GetRequiredService<MeterProvider>(),
				factory.Services.GetRequiredService<LoggerProvider>()
			],
			(BaseProvider x) => Assert.StartsWith("Noop", x.GetType().Name));
	}

	private static JobStorage Storage(IServiceProvider services) => services.GetRequiredService<JobStorage>();

	private static void AssertRecurring<TMarker>(params (string Id, string Cron)[] expected) where TMarker : class
	{
		using var factory = new IsolatedAppFactory<TMarker>();
		using var connection = Storage(factory.Services).GetConnection();

		var jobs = connection.GetRecurringJobs();

		Assert.Equal(expected, jobs.Select(x => (x.Id, x.Cron)).Order());
		Assert.All(jobs, x => Assert.Equal("Asia/Shanghai", x.TimeZoneId));
	}

	private static async Task AssertLogsAsync<T>(Func<ILogger<T>, Func<Task>> create)
	{
		var logger = new RecordingLogger<T>();
		var execute = create(logger);

		await execute().ConfigureAwait(true);
		await execute().ConfigureAwait(true);

		Assert.Collection(logger.Messages, x => Assert.EndsWith("Count:1", x), x => Assert.EndsWith("Count:2", x));
	}
}
