using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public interface INoteRepository
{
	IEnumerable<Note> GetNotesByNotebookId(int notebookId);
	IEnumerable<Note> SearchNotes(string text);
	Note? GetNoteById(int id);
	void AddNote(Note note);
	void UpdateNote(Note note);
	void DeleteNote(Note note);
	int SaveChanges();
}
