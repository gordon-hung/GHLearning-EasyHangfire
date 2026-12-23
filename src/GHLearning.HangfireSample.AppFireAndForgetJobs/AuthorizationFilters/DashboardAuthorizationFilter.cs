using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace GHLearning.HangfireSample.AppFireAndForgetJobs.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
