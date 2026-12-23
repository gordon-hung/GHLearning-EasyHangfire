using System.Net;
using GHLearning.HangfireSample.AppAuthorization.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GHLearning.HangfireSample.AppTests;

public sealed class AppAuthorizationTests : IDisposable
{
	private readonly IsolatedAppFactory<LoginController> _factory = new("Production");
	private readonly HttpClient _client;

	public AppAuthorizationTests() => _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	[Fact]
	public async Task Dashboard_Is_Closed_To_Anonymous_Users()
	{
		using var response = await _client.GetAsync("/hangfire");

		Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
	}

	[Theory]
	[InlineData("admin")]
	[InlineData("guest")]
	public async Task Dashboard_Opens_After_Login(string account)
	{
		using var login = await LoginAsync(account, account);
		using var dashboard = await _client.GetAsync("/hangfire");

		Assert.Equal("/hangfire", login.Headers.Location?.OriginalString);
		Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
	}

	[Theory]
	[InlineData("admin", "wrong", "帳號或密碼錯誤")]
	[InlineData("nobody", "admin", "帳號或密碼錯誤")]
	[InlineData("admin", "", "請輸入帳號與密碼")]
	public async Task Invalid_Login_Shows_Message(string account, string password, string message)
	{
		using var login = await LoginAsync(account, password);
		using var dashboard = await _client.GetAsync("/hangfire");

		Assert.Contains(message, WebUtility.HtmlDecode(await login.Content.ReadAsStringAsync()));
		Assert.NotEqual(HttpStatusCode.OK, dashboard.StatusCode);
	}

	[Fact]
	public async Task Opening_Login_Page_Signs_Out()
	{
		using var login = await LoginAsync("admin", "admin");

		using var page = await _client.GetAsync("/Login/Index");
		using var dashboard = await _client.GetAsync("/hangfire");

		Assert.Equal(HttpStatusCode.OK, page.StatusCode);
		Assert.NotEqual(HttpStatusCode.OK, dashboard.StatusCode);
	}

	[Theory]
	[InlineData(null, false)]
	[InlineData("id", true)]
	public void Error_Page_Only_Shows_Known_Request_Id(string? requestId, bool expected)
		=> Assert.Equal(expected, new AppAuthorization.Models.ErrorViewModel { RequestId = requestId }.ShowRequestId);

	private async Task<HttpResponseMessage> LoginAsync(string account, string password)
	{
		using var form = new FormUrlEncodedContent(new Dictionary<string, string> { ["Account"] = account, ["Password"] = password });
		return await _client.PostAsync("/Login/Login", form).ConfigureAwait(true);
	}
}
