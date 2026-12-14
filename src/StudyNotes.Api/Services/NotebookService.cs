using StudyNotes.Api.Models;
using StudyNotes.Api.Repositories;
using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public class NotebookService : INotebookService
{
	private readonly INotebookRepository _repository;
	private readonly IPdfRepository _pdfRepository;
	private readonly INoteRepository _noteRepository;

	public NotebookService(INotebookRepository repository, IPdfRepository pdfRepository, INoteRepository noteRepository)
	{
		_repository = repository;
		_pdfRepository = pdfRepository;
		_noteRepository = noteRepository;
	}

	public IEnumerable<NotebookReadDto> GetAllNotebooks(int userId)
	{
		var notebooks = _repository.GetAllNotebooks(userId);

		var result = new List<NotebookReadDto>();
		foreach (var notebook in notebooks)
		{
			result.Add(MapToDto(notebook));
		}

		return result;
	}

	public NotebookReadDto? GetNotebookById(int id, int userId)
	{
		var notebook = _repository.GetNotebookById(id, userId);
		if (notebook == null)
		{
			return null;
		}

		return MapToDto(notebook);
	}

	public NotebookReadDto? AddNotebook(NotebookWriteDto request, int userId)
	{
		var pdf = _pdfRepository.GetPdfById(request.PdfId, userId);
		if (pdf == null)
		{
			return null;
		}

		var notebook = new Notebook
		{
			UserId = userId,
			Name = request.Name,
			PdfId = request.PdfId,
			CreatedAt = DateTime.UtcNow
		};

		_repository.AddNotebook(notebook);
		_repository.SaveChanges();
		return MapToDto(notebook);
	}

	public bool DeleteNotebook(int id, int userId)
	{
		var notebook = _repository.GetNotebookById(id, userId);
		if (notebook == null)
		{
			return false;
		}

		var notes = _noteRepository.GetNotesByNotebookId(id);
		foreach (var note in notes)
		{
			_noteRepository.DeleteNote(note);
		}

		_repository.DeleteNotebook(notebook);
		_repository.SaveChanges();
		return true;
	}

	private NotebookReadDto MapToDto(Notebook notebook)
	{
		var pdf = _pdfRepository.GetPdfById(notebook.PdfId, notebook.UserId);

		return new NotebookReadDto
		{
			Id = notebook.Id,
			Name = notebook.Name,
			PdfId = notebook.PdfId,
			PdfName = pdf?.Name ?? "",
			CreatedAt = notebook.CreatedAt
		};
	}
}
