namespace GHLearning.HangfireSample.AppContinueJob.JobHandlers;

public class EnqueueHandler(
	ILogger<EnqueueHandler> logger,
	TimeProvider timeProvider)
{
	private int _count = 0;

	public Task ExecuteAsync()
	{
		_count++;
		logger.LogInformation("由HangFire排程發送，時間:{dateAt} Count:{count}", timeProvider.GetUtcNow(), _count);
		return Task.Delay(TimeSpan.FromSeconds(30));
	}
}
