using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface INoteService
{
	Task<List<NoteReadDto>> GetNotesAsync(int notebookId);
	Task<NoteReadDto> AddNoteAsync(int notebookId, NoteWriteDto request);
	Task<NoteReadDto> UpdateNoteAsync(int noteId, NoteUpdateDto request);
	Task DeleteNoteAsync(int noteId);
	Task<List<NoteSearchResultDto>> SearchAsync(string text, int? pdfId);
}
