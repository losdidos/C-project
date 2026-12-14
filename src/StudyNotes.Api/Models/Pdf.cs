namespace StudyNotes.Api.Models;

public class Pdf
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public string Name { get; set; } = "";
	public byte[] Content { get; set; } = new byte[0];
	public DateTime UploadedAt { get; set; }
}
