using StudyNotes.Api.Models;
using StudyNotes.Api.Repositories;
using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public class NoteService : INoteService
{
	private readonly INoteRepository _noteRepository;
	private readonly INotebookRepository _notebookRepository;
	private readonly IPdfRepository _pdfRepository;

	public NoteService(INoteRepository noteRepository, INotebookRepository notebookRepository, IPdfRepository pdfRepository)
	{
		_noteRepository = noteRepository;
		_notebookRepository = notebookRepository;
		_pdfRepository = pdfRepository;
	}

	public IEnumerable<NoteReadDto>? GetNotesByNotebookId(int notebookId, int userId)
	{
		var notebook = _notebookRepository.GetNotebookById(notebookId, userId);
		if (notebook == null)
		{
			return null;
		}

		var notes = _noteRepository.GetNotesByNotebookId(notebookId);

		var result = new List<NoteReadDto>();
		foreach (var note in notes)
		{
			result.Add(MapToDto(note));
		}

		return result;
	}

	public NoteReadDto? GetNoteById(int id, int userId)
	{
		var note = GetOwnNote(id, userId);
		if (note == null)
		{
			return null;
		}

		return MapToDto(note);
	}

	public NoteReadDto? AddNote(int notebookId, NoteWriteDto request, int userId)
	{
		var notebook = _notebookRepository.GetNotebookById(notebookId, userId);
		if (notebook == null)
		{
			return null;
		}

		var note = new Note
		{
			NotebookId = notebookId,
			Text = request.Text,
			SlideNumber = request.SlideNumber,
			UpdatedAt = DateTime.UtcNow
		};

		_noteRepository.AddNote(note);
		_noteRepository.SaveChanges();
		return MapToDto(note);
	}

	public NoteReadDto? UpdateNote(int id, NoteUpdateDto request, int userId)
	{
		var note = GetOwnNote(id, userId);
		if (note == null)
		{
			return null;
		}

		note.Text = request.Text;
		note.SlideNumber = request.SlideNumber;
		note.UpdatedAt = DateTime.UtcNow;

		_noteRepository.UpdateNote(note);
		_noteRepository.SaveChanges();
		return MapToDto(note);
	}

	public bool DeleteNote(int id, int userId)
	{
		var note = GetOwnNote(id, userId);
		if (note == null)
		{
			return false;
		}

		_noteRepository.DeleteNote(note);
		_noteRepository.SaveChanges();
		return true;
	}

	public IEnumerable<NoteSearchResultDto> SearchNotes(string text, int? pdfId, int userId)
	{
		var notes = _noteRepository.SearchNotes(text);

		var result = new List<NoteSearchResultDto>();
		foreach (var note in notes)
		{
			var notebook = _notebookRepository.GetNotebookById(note.NotebookId, userId);
			if (notebook == null)
			{
				continue;
			}

			if (pdfId != null && notebook.PdfId != pdfId)
			{
				continue;
			}

			var pdf = _pdfRepository.GetPdfById(notebook.PdfId, userId);

			result.Add(new NoteSearchResultDto
			{
				NoteId = note.Id,
				NotebookId = notebook.Id,
				NotebookName = notebook.Name,
				PdfName = pdf?.Name ?? "",
				Text = note.Text,
				SlideNumber = note.SlideNumber
			});
		}

		return result;
	}

	private Note? GetOwnNote(int id, int userId)
	{
		var note = _noteRepository.GetNoteById(id);
		if (note == null)
		{
			return null;
		}

		var notebook = _notebookRepository.GetNotebookById(note.NotebookId, userId);
		if (notebook == null)
		{
			return null;
		}

		return note;
	}

	private NoteReadDto MapToDto(Note note)
	{
		return new NoteReadDto
		{
			Id = note.Id,
			NotebookId = note.NotebookId,
			Text = note.Text,
			SlideNumber = note.SlideNumber,
			UpdatedAt = note.UpdatedAt
		};
	}
}
