namespace StudyNotes.Shared;

public class NoteSearchResultDto
{
	public int NoteId { get; set; }
	public int NotebookId { get; set; }
	public string NotebookName { get; set; } = "";
	public string PdfName { get; set; } = "";
	public string Text { get; set; } = "";
	public int? SlideNumber { get; set; }
}
