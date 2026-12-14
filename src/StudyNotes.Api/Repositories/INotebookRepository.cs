using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public interface INotebookRepository
{
	IEnumerable<Notebook> GetAllNotebooks(int userId);
	IEnumerable<Notebook> GetNotebooksByPdfId(int pdfId);
	Notebook? GetNotebookById(int id, int userId);
	void AddNotebook(Notebook notebook);
	void DeleteNotebook(Notebook notebook);
	int SaveChanges();
}
