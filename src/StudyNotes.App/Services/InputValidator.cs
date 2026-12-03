using System.ComponentModel.DataAnnotations;

namespace StudyNotes.App.Services;

public static class InputValidator
{
	public static string GetFirstError(object request)
	{
		List<ValidationResult> results = new List<ValidationResult>();
		ValidationContext context = new ValidationContext(request);

		bool isValid = Validator.TryValidateObject(request, context, results, true);
		if (isValid)
		{
			return "";
		}

		return results[0].ErrorMessage ?? "The input is not valid.";
	}
}
