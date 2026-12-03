using System.ComponentModel.DataAnnotations;

namespace StudyNotes.Shared;

public class LoginRequest
{
	[Required(ErrorMessage = "Fill in your email.")]
	[EmailAddress(ErrorMessage = "This is not a valid email address.")]
	public string Email { get; set; } = "";

	[Required(ErrorMessage = "Fill in your password.")]
	public string Password { get; set; } = "";
}
