using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public interface IAuthService
{
	AuthResponse? Register(RegisterRequest request);
	AuthResponse? Login(LoginRequest request);
}