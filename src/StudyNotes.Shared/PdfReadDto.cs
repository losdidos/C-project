namespace StudyNotes.Shared;

public class PdfReadDto
{
	public int Id { get; set; }
	public string Name { get; set; } = "";
	public long SizeInBytes { get; set; }
	public DateTime UploadedAt { get; set; }
}
