using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;

namespace StudyNotes.App.Services;

public class PdfPageRenderer : IPdfPageRenderer
{
	private const int ImageWidth = 1600;

	public async Task<int> GetPageCountAsync(string filePath)
	{
		PdfDocument document = await LoadDocumentAsync(filePath);
		return (int)document.PageCount;
	}

	public async Task<byte[]> RenderPageAsync(string filePath, int pageNumber)
	{
		PdfDocument document = await LoadDocumentAsync(filePath);

		using PdfPage page = document.GetPage((uint)(pageNumber - 1));
		using InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();

		PdfPageRenderOptions options = new PdfPageRenderOptions();
		options.DestinationWidth = ImageWidth;
		await page.RenderToStreamAsync(stream, options);

		byte[] bytes = new byte[stream.Size];
		using DataReader reader = new DataReader(stream.GetInputStreamAt(0));
		await reader.LoadAsync((uint)stream.Size);
		reader.ReadBytes(bytes);
		return bytes;
	}

	private static async Task<PdfDocument> LoadDocumentAsync(string filePath)
	{
		StorageFile file = await StorageFile.GetFileFromPathAsync(filePath);
		return await PdfDocument.LoadFromFileAsync(file);
	}
}
