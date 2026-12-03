using StudyNotes.Shared;

namespace StudyNotes.App.Services.Mock;

public class MockNoteService : INoteService
{
	private readonly MockData _data;

	public MockNoteService(MockData data)
	{
		_data = data;
	}

	public Task<List<NoteDto>> GetNotesAsync(int notebookId)
	{
		List<NoteDto> notes = _data.Notes.Where(note => note.NotebookId == notebookId).OrderBy(note => note.Id).ToList();
		return Task.FromResult(notes);
	}

	public Task<NoteDto> AddNoteAsync(int notebookId, SaveNoteRequest request)
	{
		bool notebookExists = _data.Notebooks.Any(notebook => notebook.Id == notebookId);
		if (!notebookExists)
		{
			throw new ServiceException("This notebook does not exist.");
		}

		NoteDto note = new NoteDto();
		note.Id = _data.GetNextId();
		note.NotebookId = notebookId;
		note.Text = request.Text.Trim();
		note.SlideNumber = request.SlideNumber;
		note.UpdatedAt = DateTime.Now;

		_data.Notes.Add(note);
		return Task.FromResult(note);
	}

	public Task<NoteDto> UpdateNoteAsync(int noteId, SaveNoteRequest request)
	{
		NoteDto note = FindNote(noteId);
		note.Text = request.Text.Trim();
		note.SlideNumber = request.SlideNumber;
		note.UpdatedAt = DateTime.Now;
		return Task.FromResult(note);
	}

	public Task DeleteNoteAsync(int noteId)
	{
		NoteDto note = FindNote(noteId);
		_data.Notes.Remove(note);
		return Task.CompletedTask;
	}

	public Task<List<NoteSearchResultDto>> SearchAsync(string text, int? pdfId)
	{
		List<NoteSearchResultDto> results = new List<NoteSearchResultDto>();

		foreach (NoteDto note in _data.Notes)
		{
			NotebookDto? notebook = _data.Notebooks.FirstOrDefault(notebook => notebook.Id == note.NotebookId);
			if (notebook == null)
			{
				continue;
			}

			if (pdfId != null && notebook.PdfId != pdfId)
			{
				continue;
			}

			if (!note.Text.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			NoteSearchResultDto result = new NoteSearchResultDto();
			result.NoteId = note.Id;
			result.NotebookId = notebook.Id;
			result.NotebookName = notebook.Name;
			result.PdfName = notebook.PdfName;
			result.Text = note.Text;
			result.SlideNumber = note.SlideNumber;
			results.Add(result);
		}

		return Task.FromResult(results);
	}

	private NoteDto FindNote(int noteId)
	{
		NoteDto? note = _data.Notes.FirstOrDefault(note => note.Id == noteId);
		if (note == null)
		{
			throw new ServiceException("This note does not exist.");
		}

		return note;
	}
}
