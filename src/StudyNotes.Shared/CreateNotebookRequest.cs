using System.ComponentModel.DataAnnotations;

namespace StudyNotes.Shared;

public class CreateNotebookRequest
{
	[Required(ErrorMessage = "Give the notebook a name.")]
	[MaxLength(100, ErrorMessage = "The name can be at most 100 characters.")]
	public string Name { get; set; } = "";

	[Range(1, int.MaxValue, ErrorMessage = "Choose a PDF.")]
	public int PdfId { get; set; }
}
