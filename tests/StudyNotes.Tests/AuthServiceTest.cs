using Microsoft.Extensions.Configuration;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Tests;

public class AuthServiceTests
{
	private AuthService CreateService()
	{
		var settings = new Dictionary<string, string?>
		{
			{ "Jwt:Key", "this-is-a-test-key-only-for-the-unit-tests-123456" }
		};
		var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
		return new AuthService(new MockUserRepository(), configuration);
	}

	[Fact]
	public void Register_NewEmail_ReturnsToken()
	{
		var service = CreateService();

		var result = service.Register(new RegisterRequest { Email = "test@test.com", Password = "password123" });

		Assert.NotNull(result);
		Assert.NotEqual("", result.Token);
	}

	[Fact]
	public void Register_SameEmailTwice_ReturnsNull()
	{
		var service = CreateService();
		service.Register(new RegisterRequest { Email = "test@test.com", Password = "password123" });

		var result = service.Register(new RegisterRequest { Email = "test@test.com", Password = "otherpassword" });

		Assert.Null(result);
	}

	[Fact]
	public void Login_RightPassword_ReturnsToken()
	{
		var service = CreateService();
		service.Register(new RegisterRequest { Email = "test@test.com", Password = "password123" });

		var result = service.Login(new LoginRequest { Email = "test@test.com", Password = "password123" });

		Assert.NotNull(result);
		Assert.NotEqual("", result.Token);
	}

	[Fact]
	public void Login_WrongPassword_ReturnsNull()
	{
		var service = CreateService();
		service.Register(new RegisterRequest { Email = "test@test.com", Password = "password123" });

		var result = service.Login(new LoginRequest { Email = "test@test.com", Password = "wrongpassword" });

		Assert.Null(result);
	}

	[Fact]
	public void Login_UnknownEmail_ReturnsNull()
	{
		var service = CreateService();

		var result = service.Login(new LoginRequest { Email = "nobody@test.com", Password = "password123" });

		Assert.Null(result);
	}
}