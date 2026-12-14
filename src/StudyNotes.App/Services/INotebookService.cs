using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface INotebookService
{
	Task<List<NotebookReadDto>> GetNotebooksAsync();
	Task<NotebookReadDto> GetNotebookAsync(int notebookId);
	Task<NotebookReadDto> CreateNotebookAsync(NotebookWriteDto request);
	Task DeleteNotebookAsync(int notebookId);
}
