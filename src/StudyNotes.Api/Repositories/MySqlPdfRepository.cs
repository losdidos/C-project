using StudyNotes.Api.Data;
using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public class MySqlPdfRepository : IPdfRepository
{
	private readonly StudyNotesContext _context;

	public MySqlPdfRepository(StudyNotesContext context)
	{
		_context = context;
	}

	public IEnumerable<Pdf> GetAllPdfs(int userId)
	{
		return _context.Pdfs.Where(p => p.UserId == userId).ToList();
	}

	public Pdf? GetPdfById(int id, int userId)
	{
		return _context.Pdfs.FirstOrDefault(p => p.Id == id && p.UserId == userId);
	}

	public void AddPdf(Pdf pdf)
	{
		_context.Pdfs.Add(pdf);
	}

	public void UpdatePdf(Pdf pdf)
	{
		//Nothing needs to be implemented here
	}

	public void DeletePdf(Pdf pdf)
	{
		_context.Pdfs.Remove(pdf);
	}

	public int SaveChanges()
	{
		return _context.SaveChanges();
	}
}
