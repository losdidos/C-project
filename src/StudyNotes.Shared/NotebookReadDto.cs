namespace StudyNotes.Shared;

public class NotebookReadDto
{
	public int Id { get; set; }
	public string Name { get; set; } = "";
	public int PdfId { get; set; }
	public string PdfName { get; set; } = "";
	public DateTime CreatedAt { get; set; }
}
