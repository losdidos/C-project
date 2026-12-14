using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public interface IPdfService
{
	IEnumerable<PdfReadDto> GetAllPdfs(int userId);
	PdfReadDto? GetPdfById(int id, int userId);
	byte[]? GetPdfContent(int id, int userId);
	bool IsTooBig(IFormFile file);
	bool IsPdf(IFormFile file);
	PdfReadDto AddPdf(IFormFile file, int userId);
	bool RenamePdf(int id, PdfUpdateDto request, int userId);
	bool DeletePdf(int id, int userId);
}
