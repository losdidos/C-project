using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface INoteService
{
	Task<List<NoteDto>> GetNotesAsync(int notebookId);
	Task<NoteDto> AddNoteAsync(int notebookId, SaveNoteRequest request);
	Task<NoteDto> UpdateNoteAsync(int noteId, SaveNoteRequest request);
	Task DeleteNoteAsync(int noteId);
	Task<List<NoteSearchResultDto>> SearchAsync(string text, int? pdfId);
}
