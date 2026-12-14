using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public interface IPdfRepository
{
	IEnumerable<Pdf> GetAllPdfs(int userId);
	Pdf? GetPdfById(int id, int userId);
	void AddPdf(Pdf pdf);
	void UpdatePdf(Pdf pdf);
	void DeletePdf(Pdf pdf);
	int SaveChanges();
}
