using StudyNotes.Shared;

namespace StudyNotes.App.Services.Api;

public class ApiPdfService : IPdfService
{
	private readonly ApiClient _api;

	public ApiPdfService(ApiClient api)
	{
		_api = api;
	}

	public async Task<List<PdfReadDto>> GetPdfsAsync()
	{
		return await _api.GetAsync<List<PdfReadDto>>("pdfs");
	}

	public async Task<PdfReadDto> UploadAsync(FileResult file)
	{
		using Stream stream = await file.OpenReadAsync();

		MultipartFormDataContent content = new MultipartFormDataContent();
		content.Add(new StreamContent(stream), "file", file.FileName);

		return await _api.PostAsync<PdfReadDto>("pdfs", content);
	}

	public async Task RenameAsync(int pdfId, PdfUpdateDto request)
	{
		await _api.PutAsync("pdfs/" + pdfId, request);
	}

	public async Task DeleteAsync(int pdfId)
	{
		await _api.DeleteAsync("pdfs/" + pdfId);
	}

	public async Task<string> GetPdfFilePathAsync(int pdfId)
	{
		byte[] content = await _api.GetBytesAsync("pdfs/" + pdfId + "/file");

		string filePath = Path.Combine(FileSystem.CacheDirectory, pdfId + ".pdf");
		await File.WriteAllBytesAsync(filePath, content);
		return filePath;
	}
}
