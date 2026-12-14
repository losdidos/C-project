using Microsoft.AspNetCore.Mvc;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
	private readonly IAuthService _service;
	private readonly ILogger<AuthController> _logger;

	public AuthController(IAuthService service, ILogger<AuthController> logger)
	{
		_service = service;
		_logger = logger;
	}

	[HttpPost("register")]
	public ActionResult<AuthResponse> Register(RegisterRequest request)
	{
		var response = _service.Register(request);
		if (response == null)
		{
			_logger.LogWarning("Register failed: email {Email} is already used", request.Email);
			return Conflict("This email is already used.");
		}
		_logger.LogInformation("New user registered: {Email}", response.Email);
		return Ok(response);
	}

	[HttpPost("login")]
	public ActionResult<AuthResponse> Login(LoginRequest request)
	{
		var response = _service.Login(request);
		if (response == null)
		{
			_logger.LogWarning("Login failed for {Email}", request.Email);
			return Unauthorized("Wrong email or password.");
		}
		_logger.LogInformation("User logged in: {Email}", response.Email);
		return Ok(response);
	}
}