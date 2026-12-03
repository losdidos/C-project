using System.ComponentModel.DataAnnotations;

namespace StudyNotes.Shared;

public class RenameRequest
{
	[Required(ErrorMessage = "The name cannot be empty.")]
	[MaxLength(100, ErrorMessage = "The name can be at most 100 characters.")]
	public string Name { get; set; } = "";
}
