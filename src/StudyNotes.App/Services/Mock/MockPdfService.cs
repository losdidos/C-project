using System.Text;
using StudyNotes.Shared;

namespace StudyNotes.App.Services.Mock;

public class MockPdfService : IPdfService
{
	private const long MaxSizeInBytes = 50 * 1024 * 1024;

	private readonly MockData _data;

	public MockPdfService(MockData data)
	{
		_data = data;
	}

	public Task<List<PdfDto>> GetPdfsAsync()
	{
		List<PdfDto> pdfs = _data.Pdfs.OrderBy(pdf => pdf.Name).ToList();
		return Task.FromResult(pdfs);
	}

	public async Task<PdfDto> UploadAsync(FileResult file)
	{
		byte[] content = await ReadAllBytesAsync(file);

		if (content.Length > MaxSizeInBytes)
		{
			throw new ServiceException("The PDF is too big. The limit is 50 MB.");
		}

		if (!IsPdf(content))
		{
			throw new ServiceException("This file is not a PDF.");
		}

		PdfDto pdf = new PdfDto();
		pdf.Id = _data.GetNextId();
		pdf.Name = Path.GetFileNameWithoutExtension(file.FileName);
		pdf.SizeInBytes = content.Length;
		pdf.UploadedAt = DateTime.Now;

		Directory.CreateDirectory(GetFolder());
		await File.WriteAllBytesAsync(GetFilePath(pdf.Id), content);

		_data.Pdfs.Add(pdf);
		return pdf;
	}

	public Task RenameAsync(int pdfId, RenameRequest request)
	{
		PdfDto pdf = FindPdf(pdfId);
		pdf.Name = request.Name.Trim();

		foreach (NotebookDto notebook in _data.Notebooks)
		{
			if (notebook.PdfId == pdfId)
			{
				notebook.PdfName = pdf.Name;
			}
		}

		return Task.CompletedTask;
	}

	public Task DeleteAsync(int pdfId)
	{
		PdfDto pdf = FindPdf(pdfId);

		List<NotebookDto> notebooks = _data.Notebooks.Where(notebook => notebook.PdfId == pdfId).ToList();
		foreach (NotebookDto notebook in notebooks)
		{
			_data.Notes.RemoveAll(note => note.NotebookId == notebook.Id);
			_data.Notebooks.Remove(notebook);
		}

		_data.Pdfs.Remove(pdf);
		File.Delete(GetFilePath(pdfId));
		return Task.CompletedTask;
	}

	public Task<string> GetPdfFilePathAsync(int pdfId)
	{
		FindPdf(pdfId);
		return Task.FromResult(GetFilePath(pdfId));
	}

	private PdfDto FindPdf(int pdfId)
	{
		PdfDto? pdf = _data.Pdfs.FirstOrDefault(pdf => pdf.Id == pdfId);
		if (pdf == null)
		{
			throw new ServiceException("This PDF does not exist.");
		}

		return pdf;
	}

	private static async Task<byte[]> ReadAllBytesAsync(FileResult file)
	{
		using Stream stream = await file.OpenReadAsync();
		using MemoryStream memory = new MemoryStream();
		await stream.CopyToAsync(memory);
		return memory.ToArray();
	}

	private static bool IsPdf(byte[] content)
	{
		if (content.Length < 5)
		{
			return false;
		}

		string start = Encoding.ASCII.GetString(content, 0, 5);
		return start == "%PDF-";
	}

	private static string GetFolder()
	{
		return Path.Combine(FileSystem.AppDataDirectory, "pdfs");
	}

	private static string GetFilePath(int pdfId)
	{
		return Path.Combine(GetFolder(), pdfId + ".pdf");
	}
}
