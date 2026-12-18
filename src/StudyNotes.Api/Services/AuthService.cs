using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StudyNotes.Api.Models;
using StudyNotes.Api.Repositories;
using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public class AuthService : IAuthService
{
	private readonly IUserRepository _repository;
	private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();
	private readonly IConfiguration _configuration;

	public AuthService(IUserRepository repository, IConfiguration configuration)
	{
		_repository = repository;
		_configuration = configuration;
	}

	public AuthResponse? Register(RegisterRequest request)
	{
		var email = request.Email.Trim().ToLower();
		if (_repository.GetUserByEmail(email) != null)
		{
			return null;
		}

		var user = new User
		{
			Email = email
		};
		user.PasswordHash = _hasher.HashPassword(user, request.Password);

		_repository.AddUser(user);
		_repository.SaveChanges();
		return CreateResponse(user);
	}

	public AuthResponse? Login(LoginRequest request)
	{
		var email = request.Email.Trim().ToLower();
		var user = _repository.GetUserByEmail(email);
		if (user == null)
		{
			return null;
		}

		var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
		if (result == PasswordVerificationResult.Failed)
		{
			return null;
		}

		return CreateResponse(user); //makes the token
	}

	private AuthResponse CreateResponse(User user)
	{
		return new AuthResponse
		{
			Email = user.Email,
			Token = CreateToken(user)
		};
	}

	private string CreateToken(User user)
	{
		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

		var claims = new List<Claim>
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Email, user.Email)
		};

		var descriptor = new SecurityTokenDescriptor
		{
			Subject = new ClaimsIdentity(claims),
			Expires = DateTime.UtcNow.AddDays(7),
			SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
		};

		var handler = new JsonWebTokenHandler();
		return handler.CreateToken(descriptor);
	}
}