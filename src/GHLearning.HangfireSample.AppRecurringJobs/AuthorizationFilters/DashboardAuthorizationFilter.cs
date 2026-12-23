using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace GHLearning.HangfireSample.AppRecurringJobs.AuthorizationFilters;

public class DashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
	public bool Authorize([NotNull] DashboardContext context) => true;
}
