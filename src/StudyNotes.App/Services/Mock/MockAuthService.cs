using StudyNotes.Shared;

namespace StudyNotes.App.Services.Mock;

public class MockAuthService : IAuthService
{
	private readonly MockData _data;

	public MockAuthService(MockData data)
	{
		_data = data;
	}

	public Task<AuthResponse> RegisterAsync(RegisterRequest request)
	{
		string email = request.Email.Trim().ToLower();
		if (_data.Users.ContainsKey(email))
		{
			throw new ServiceException("This email is already used.");
		}

		_data.Users.Add(email, request.Password);
		return Task.FromResult(CreateResponse(email));
	}

	public Task<AuthResponse> LoginAsync(LoginRequest request)
	{
		string email = request.Email.Trim().ToLower();
		if (!_data.Users.ContainsKey(email) || _data.Users[email] != request.Password)
		{
			throw new ServiceException("The email or the password is wrong.");
		}

		return Task.FromResult(CreateResponse(email));
	}

	public Task LogoutAsync()
	{
		return Task.CompletedTask;
	}

	private static AuthResponse CreateResponse(string email)
	{
		AuthResponse response = new AuthResponse();
		response.Email = email;
		response.Token = "mock-token";
		return response;
	}
}
