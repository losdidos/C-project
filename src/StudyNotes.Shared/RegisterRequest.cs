using System.ComponentModel.DataAnnotations;

namespace StudyNotes.Shared;

public class RegisterRequest
{
	[Required(ErrorMessage = "Fill in your email.")]
	[EmailAddress(ErrorMessage = "This is not a valid email address.")]
	public string Email { get; set; } = "";

	[Required(ErrorMessage = "Fill in a password.")]
	[MinLength(8, ErrorMessage = "The password needs at least 8 characters.")]
	public string Password { get; set; } = "";
}
