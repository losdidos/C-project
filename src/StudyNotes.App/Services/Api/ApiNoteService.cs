using Newtonsoft.Json;
using StudyNotes.Shared;

namespace StudyNotes.App.Services.Api;

public class ApiNoteService : INoteService
{
	private readonly ApiClient _api;

	public ApiNoteService(ApiClient api)
	{
		_api = api;
	}

	public async Task<List<NoteReadDto>> GetNotesAsync(int notebookId)
	{
		return await _api.GetAsync<List<NoteReadDto>>("notebooks/" + notebookId + "/notes");
	}

	public async Task<NoteReadDto> AddNoteAsync(int notebookId, NoteWriteDto request)
	{
		return await _api.PostAsync<NoteReadDto>("notebooks/" + notebookId + "/notes", ApiClient.ToJson(request));
	}

	public async Task<NoteReadDto> UpdateNoteAsync(int noteId, NoteUpdateDto request)
	{
		string json = await _api.PutAsync("notes/" + noteId, request);
		return JsonConvert.DeserializeObject<NoteReadDto>(json)!;
	}

	public async Task DeleteNoteAsync(int noteId)
	{
		await _api.DeleteAsync("notes/" + noteId);
	}

	public async Task<List<NoteSearchResultDto>> SearchAsync(string text, int? pdfId)
	{
		string url = "notes/search?text=" + Uri.EscapeDataString(text);
		if (pdfId != null)
		{
			url = url + "&pdfId=" + pdfId;
		}

		return await _api.GetAsync<List<NoteSearchResultDto>>(url);
	}
}
