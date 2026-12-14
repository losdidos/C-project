using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Api.Controllers;

[Route("api/pdfs")]
[ApiController]
[Authorize]
public class PdfsController : ControllerBase
{
	private readonly IPdfService _service;

	public PdfsController(IPdfService service)
	{
		_service = service;
	}

	[HttpGet]
	public ActionResult<IEnumerable<PdfReadDto>> GetAllPdfs()
	{
		var pdfs = _service.GetAllPdfs(GetUserId());
		return Ok(pdfs);
	}

	[HttpGet("{id}", Name = "GetPdfById")]
	public ActionResult<PdfReadDto> GetPdfById(int id)
	{
		var pdf = _service.GetPdfById(id, GetUserId());
		if (pdf != null)
		{
			return Ok(pdf);
		}
		return NotFound();
	}

	[HttpGet("{id}/file")]
	public ActionResult GetPdfFile(int id)
	{
		var content = _service.GetPdfContent(id, GetUserId());
		if (content == null)
		{
			return NotFound();
		}
		return File(content, "application/pdf");
	}

	[HttpPost]
	[RequestSizeLimit(60 * 1024 * 1024)]
	public ActionResult<PdfReadDto> AddPdf(IFormFile file)
	{
		if (_service.IsTooBig(file))
		{
			return StatusCode(413, "The PDF can be at most 50 MB.");
		}
		if (!_service.IsPdf(file))
		{
			return BadRequest("This file is not a PDF.");
		}

		var pdf = _service.AddPdf(file, GetUserId());
		return CreatedAtRoute(nameof(GetPdfById), new { Id = pdf.Id }, pdf);
	}

	[HttpPut("{id}")]
	public ActionResult RenamePdf(int id, PdfUpdateDto request)
	{
		var isRenamed = _service.RenamePdf(id, request, GetUserId());
		if (!isRenamed)
		{
			return NotFound();
		}
		return NoContent();
	}

	[HttpDelete("{id}")]
	public ActionResult DeletePdf(int id)
	{
		var isDeleted = _service.DeletePdf(id, GetUserId());
		if (!isDeleted)
		{
			return NotFound();
		}
		return NoContent();
	}

	private int GetUserId()
	{
		return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
	}
}
