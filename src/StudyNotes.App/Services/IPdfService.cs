using StudyNotes.Shared;

namespace StudyNotes.App.Services;

public interface IPdfService
{
	Task<List<PdfReadDto>> GetPdfsAsync();
	Task<PdfReadDto> UploadAsync(FileResult file);
	Task RenameAsync(int pdfId, PdfUpdateDto request);
	Task DeleteAsync(int pdfId);
	Task<string> GetPdfFilePathAsync(int pdfId);
}
