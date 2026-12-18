using StudyNotes.Shared;

namespace StudyNotes.App.Services.Api;

public class ApiAuthService : IAuthService
{
	private readonly ApiClient _api;

	public ApiAuthService(ApiClient api)
	{
		_api = api;
	}

	public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
	{
		AuthResponse response = await _api.PostAsync<AuthResponse>("auth/register", ApiClient.ToJson(request));
		await SecureStorage.Default.SetAsync("token", response.Token);
		return response;
	}

	public async Task<AuthResponse> LoginAsync(LoginRequest request)
	{
		AuthResponse response = await _api.PostAsync<AuthResponse>("auth/login", ApiClient.ToJson(request));
		await SecureStorage.Default.SetAsync("token", response.Token); // store the token securely
		return response;
	}

	public Task LogoutAsync()
	{
		SecureStorage.Default.Remove("token");
		return Task.CompletedTask;
	}
}