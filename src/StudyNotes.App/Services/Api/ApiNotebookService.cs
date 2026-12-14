using StudyNotes.Shared;

namespace StudyNotes.App.Services.Api;

public class ApiNotebookService : INotebookService
{
	private readonly ApiClient _api;

	public ApiNotebookService(ApiClient api)
	{
		_api = api;
	}

	public async Task<List<NotebookReadDto>> GetNotebooksAsync()
	{
		return await _api.GetAsync<List<NotebookReadDto>>("notebooks");
	}

	public async Task<NotebookReadDto> GetNotebookAsync(int notebookId)
	{
		return await _api.GetAsync<NotebookReadDto>("notebooks/" + notebookId);
	}

	public async Task<NotebookReadDto> CreateNotebookAsync(NotebookWriteDto request)
	{
		return await _api.PostAsync<NotebookReadDto>("notebooks", ApiClient.ToJson(request));
	}

	public async Task DeleteNotebookAsync(int notebookId)
	{
		await _api.DeleteAsync("notebooks/" + notebookId);
	}
}
