using StudyNotes.Shared;

namespace StudyNotes.App.Services.Mock;

public class MockNotebookService : INotebookService
{
	private readonly MockData _data;

	public MockNotebookService(MockData data)
	{
		_data = data;
	}

	public Task<List<NotebookDto>> GetNotebooksAsync()
	{
		List<NotebookDto> notebooks = _data.Notebooks.OrderByDescending(notebook => notebook.CreatedAt).ToList();
		return Task.FromResult(notebooks);
	}

	public Task<NotebookDto> GetNotebookAsync(int notebookId)
	{
		return Task.FromResult(FindNotebook(notebookId));
	}

	public Task<NotebookDto> CreateNotebookAsync(CreateNotebookRequest request)
	{
		PdfDto? pdf = _data.Pdfs.FirstOrDefault(pdf => pdf.Id == request.PdfId);
		if (pdf == null)
		{
			throw new ServiceException("This PDF does not exist.");
		}

		NotebookDto notebook = new NotebookDto();
		notebook.Id = _data.GetNextId();
		notebook.Name = request.Name.Trim();
		notebook.PdfId = pdf.Id;
		notebook.PdfName = pdf.Name;
		notebook.CreatedAt = DateTime.Now;

		_data.Notebooks.Add(notebook);
		return Task.FromResult(notebook);
	}

	public Task DeleteNotebookAsync(int notebookId)
	{
		NotebookDto notebook = FindNotebook(notebookId);

		_data.Notes.RemoveAll(note => note.NotebookId == notebookId);
		_data.Notebooks.Remove(notebook);
		return Task.CompletedTask;
	}

	private NotebookDto FindNotebook(int notebookId)
	{
		NotebookDto? notebook = _data.Notebooks.FirstOrDefault(notebook => notebook.Id == notebookId);
		if (notebook == null)
		{
			throw new ServiceException("This notebook does not exist.");
		}

		return notebook;
	}
}
