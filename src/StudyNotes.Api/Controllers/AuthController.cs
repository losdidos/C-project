using Microsoft.AspNetCore.Mvc;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
	private readonly IAuthService _service;

	public AuthController(IAuthService service)
	{
		_service = service;
	}

	[HttpPost("register")]
	public ActionResult<AuthResponse> Register(RegisterRequest request)
	{
		var response = _service.Register(request);
		if (response == null)
		{
			return Conflict("This email is already used.");
		}
		return Ok(response);
	}

	[HttpPost("login")]
	public ActionResult<AuthResponse> Login(LoginRequest request)
	{
		var response = _service.Login(request);
		if (response == null)
		{
			return Unauthorized("Wrong email or password.");
		}
		return Ok(response);
	}
}