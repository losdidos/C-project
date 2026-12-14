using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using StudyNotes.Shared;

namespace StudyNotes.Tests;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly HttpClient _client;

	public ApiTests(WebApplicationFactory<Program> factory)
	{
		_client = factory.WithWebHostBuilder(builder =>
		{
			builder.UseSetting("Jwt:Key", "this-is-a-test-key-only-for-the-integration-tests");
		}).CreateClient();
	}

	[Fact]
	public async Task GetPdfs_WithoutToken_Returns401()
	{
		var response = await _client.GetAsync("/api/pdfs");

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task GetNotebooks_WithoutToken_Returns401()
	{
		var response = await _client.GetAsync("/api/notebooks");

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task GetPdfs_WithFakeToken_Returns401()
	{
		var request = new HttpRequestMessage(HttpMethod.Get, "/api/pdfs");
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "this.is.not-a-real-token");

		var response = await _client.SendAsync(request);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Fact]
	public async Task Login_UnknownUser_Returns401()
	{
		var login = new LoginRequest { Email = "nobody-test@test.com", Password = "password123" };

		var response = await _client.PostAsJsonAsync("/api/auth/login", login);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}
}