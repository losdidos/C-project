using StudyNotes.Api.Data;
using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public class MySqlNotebookRepository : INotebookRepository
{
	private readonly StudyNotesContext _context;

	public MySqlNotebookRepository(StudyNotesContext context)
	{
		_context = context;
	}

	public IEnumerable<Notebook> GetAllNotebooks(int userId)
	{
		return _context.Notebooks.Where(n => n.UserId == userId).ToList();
	}

	public IEnumerable<Notebook> GetNotebooksByPdfId(int pdfId)
	{
		return _context.Notebooks.Where(n => n.PdfId == pdfId).ToList();
	}

	public Notebook? GetNotebookById(int id, int userId)
	{
		return _context.Notebooks.FirstOrDefault(n => n.Id == id && n.UserId == userId);
	}

	public void AddNotebook(Notebook notebook)
	{
		_context.Notebooks.Add(notebook);
	}

	public void DeleteNotebook(Notebook notebook)
	{
		_context.Notebooks.Remove(notebook);
	}

	public int SaveChanges()
	{
		return _context.SaveChanges();
	}
}
