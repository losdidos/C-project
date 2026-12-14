namespace StudyNotes.Api.Models;

public class Notebook
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public string Name { get; set; } = "";
	public int PdfId { get; set; }
	public DateTime CreatedAt { get; set; }
}
