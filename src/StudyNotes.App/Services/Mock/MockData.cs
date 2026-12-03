using StudyNotes.Shared;

namespace StudyNotes.App.Services.Mock;

public class MockData
{
	private int _nextId = 1;

	public Dictionary<string, string> Users { get; } = new Dictionary<string, string>();
	public List<PdfDto> Pdfs { get; } = new List<PdfDto>();
	public List<NotebookDto> Notebooks { get; } = new List<NotebookDto>();
	public List<NoteDto> Notes { get; } = new List<NoteDto>();

	public int GetNextId()
	{
		int id = _nextId;
		_nextId++;
		return id;
	}
}
