using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface IAuthService
{
	Task<AuthResponse> RegisterAsync(RegisterRequest request);
	Task<AuthResponse> LoginAsync(LoginRequest request);
	Task LogoutAsync();
}
