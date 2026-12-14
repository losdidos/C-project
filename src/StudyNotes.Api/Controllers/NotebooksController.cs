using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Api.Controllers;

[Route("api/notebooks")]
[ApiController]
[Authorize]
public class NotebooksController : ControllerBase
{
	private readonly INotebookService _service;

	public NotebooksController(INotebookService service)
	{
		_service = service;
	}

	[HttpGet]
	public ActionResult<IEnumerable<NotebookReadDto>> GetAllNotebooks()
	{
		var notebooks = _service.GetAllNotebooks(GetUserId());
		return Ok(notebooks);
	}

	[HttpGet("{id}", Name = "GetNotebookById")]
	public ActionResult<NotebookReadDto> GetNotebookById(int id)
	{
		var notebook = _service.GetNotebookById(id, GetUserId());
		if (notebook != null)
		{
			return Ok(notebook);
		}
		return NotFound();
	}

	[HttpPost]
	public ActionResult<NotebookReadDto> AddNotebook(NotebookWriteDto request)
	{
		var notebook = _service.AddNotebook(request, GetUserId());
		if (notebook == null)
		{
			return BadRequest("This PDF does not exist.");
		}
		return CreatedAtRoute(nameof(GetNotebookById), new { Id = notebook.Id }, notebook);
	}

	[HttpDelete("{id}")]
	public ActionResult DeleteNotebook(int id)
	{
		var isDeleted = _service.DeleteNotebook(id, GetUserId());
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
