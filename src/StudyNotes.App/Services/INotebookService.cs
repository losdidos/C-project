using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface INotebookService
{
	Task<List<NotebookDto>> GetNotebooksAsync();
	Task<NotebookDto> GetNotebookAsync(int notebookId);
	Task<NotebookDto> CreateNotebookAsync(CreateNotebookRequest request);
	Task DeleteNotebookAsync(int notebookId);
}
