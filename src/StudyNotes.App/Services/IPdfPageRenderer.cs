namespace StudyNotes.App.Services;

public interface IPdfPageRenderer
{
	Task<int> GetPageCountAsync(string filePath);
	Task<byte[]> RenderPageAsync(string filePath, int pageNumber);
}
