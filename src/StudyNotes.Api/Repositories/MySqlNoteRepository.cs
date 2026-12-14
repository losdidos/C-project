using StudyNotes.Api.Data;
using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public class MySqlNoteRepository : INoteRepository
{
	private readonly StudyNotesContext _context;

	public MySqlNoteRepository(StudyNotesContext context)
	{
		_context = context;
	}

	public IEnumerable<Note> GetNotesByNotebookId(int notebookId)
	{
		return _context.Notes.Where(n => n.NotebookId == notebookId).ToList();
	}

	public IEnumerable<Note> SearchNotes(string text)
	{
		return _context.Notes.Where(n => n.Text.Contains(text)).ToList();
	}

	public Note? GetNoteById(int id)
	{
		return _context.Notes.FirstOrDefault(n => n.Id == id);
	}

	public void AddNote(Note note)
	{
		_context.Notes.Add(note);
	}

	public void UpdateNote(Note note)
	{
		//Nothing needs to be implemented here
	}

	public void DeleteNote(Note note)
	{
		_context.Notes.Remove(note);
	}

	public int SaveChanges()
	{
		return _context.SaveChanges();
	}
}
