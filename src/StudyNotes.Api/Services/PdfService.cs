using System.Text;
using StudyNotes.Api.Models;
using StudyNotes.Api.Repositories;
using StudyNotes.Shared;

namespace StudyNotes.Api.Services;

public class PdfService : IPdfService
{
	public const long MaxSizeInBytes = 50 * 1024 * 1024;

	private readonly IPdfRepository _pdfRepository;
	private readonly INotebookRepository _notebookRepository;
	private readonly INoteRepository _noteRepository;

	public PdfService(IPdfRepository pdfRepository, INotebookRepository notebookRepository, INoteRepository noteRepository)
	{
		_pdfRepository = pdfRepository;
		_notebookRepository = notebookRepository;
		_noteRepository = noteRepository;
	}

	public IEnumerable<PdfReadDto> GetAllPdfs(int userId)
	{
		var pdfs = _pdfRepository.GetAllPdfs(userId);

		var result = new List<PdfReadDto>();
		foreach (var pdf in pdfs)
		{
			result.Add(MapToDto(pdf));
		}

		return result;
	}

	public PdfReadDto? GetPdfById(int id, int userId)
	{
		var pdf = _pdfRepository.GetPdfById(id, userId);
		if (pdf == null)
		{
			return null;
		}

		return MapToDto(pdf);
	}

	public byte[]? GetPdfContent(int id, int userId)
	{
		var pdf = _pdfRepository.GetPdfById(id, userId);
		if (pdf == null)
		{
			return null;
		}

		return pdf.Content;
	}

	public bool IsTooBig(IFormFile file)
	{
		return file.Length > MaxSizeInBytes;
	}

	public bool IsPdf(IFormFile file)
	{
		var start = new byte[5];
		using var stream = file.OpenReadStream();
		var count = stream.Read(start, 0, 5);

		return count == 5 && Encoding.ASCII.GetString(start) == "%PDF-";
	}

	public PdfReadDto AddPdf(IFormFile file, int userId)
	{
		using var stream = new MemoryStream();
		file.CopyTo(stream);

		var pdf = new Pdf
		{
			UserId = userId,
			Name = Path.GetFileNameWithoutExtension(file.FileName),
			Content = stream.ToArray(),
			UploadedAt = DateTime.UtcNow
		};

		_pdfRepository.AddPdf(pdf);
		_pdfRepository.SaveChanges();
		return MapToDto(pdf);
	}

	public bool RenamePdf(int id, PdfUpdateDto request, int userId)
	{
		var pdf = _pdfRepository.GetPdfById(id, userId);
		if (pdf == null)
		{
			return false;
		}

		pdf.Name = request.Name;
		_pdfRepository.UpdatePdf(pdf);
		_pdfRepository.SaveChanges();
		return true;
	}

	public bool DeletePdf(int id, int userId)
	{
		var pdf = _pdfRepository.GetPdfById(id, userId);
		if (pdf == null)
		{
			return false;
		}

		var notebooks = _notebookRepository.GetNotebooksByPdfId(id);
		foreach (var notebook in notebooks)
		{
			var notes = _noteRepository.GetNotesByNotebookId(notebook.Id);
			foreach (var note in notes)
			{
				_noteRepository.DeleteNote(note);
			}
			_notebookRepository.DeleteNotebook(notebook);
		}

		_pdfRepository.DeletePdf(pdf);
		_pdfRepository.SaveChanges();
		return true;
	}

	private PdfReadDto MapToDto(Pdf pdf)
	{
		return new PdfReadDto
		{
			Id = pdf.Id,
			Name = pdf.Name,
			SizeInBytes = pdf.Content.Length,
			UploadedAt = pdf.UploadedAt
		};
	}
}
