using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public interface INoteService
{
	IEnumerable<NoteReadDto>? GetNotesByNotebookId(int notebookId, int userId);
	NoteReadDto? GetNoteById(int id, int userId);
	NoteReadDto? AddNote(int notebookId, NoteWriteDto request, int userId);
	NoteReadDto? UpdateNote(int id, NoteUpdateDto request, int userId);
	bool DeleteNote(int id, int userId);
	IEnumerable<NoteSearchResultDto> SearchNotes(string text, int? pdfId, int userId);
}
