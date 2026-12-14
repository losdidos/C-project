using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public interface INotebookService
{
	IEnumerable<NotebookReadDto> GetAllNotebooks(int userId);
	NotebookReadDto? GetNotebookById(int id, int userId);
	NotebookReadDto? AddNotebook(NotebookWriteDto request, int userId);
	bool DeleteNotebook(int id, int userId);
}
