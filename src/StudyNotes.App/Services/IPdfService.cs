using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface IPdfService
{
	Task<List<PdfDto>> GetPdfsAsync();
	Task<PdfDto> UploadAsync(FileResult file);
	Task RenameAsync(int pdfId, RenameRequest request);
	Task DeleteAsync(int pdfId);
	Task<string> GetPdfFilePathAsync(int pdfId);
}
