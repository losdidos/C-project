namespace StudyNotes.Shared;

public class NoteReadDto
{
	public int Id { get; set; }
	public int NotebookId { get; set; }
	public string Text { get; set; } = "";
	public int? SlideNumber { get; set; }
	public DateTime UpdatedAt { get; set; }
}
