using System.ComponentModel.DataAnnotations;

namespace StudyNotes.Shared;

public class SaveNoteRequest
{
	[Required(ErrorMessage = "A note cannot be empty.")]
	public string Text { get; set; } = "";

	[Range(1, int.MaxValue, ErrorMessage = "The slide number is not valid.")]
	public int? SlideNumber { get; set; }
}
