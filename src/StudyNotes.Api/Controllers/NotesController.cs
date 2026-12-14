using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyNotes.Api.Services;
using StudyNotes.Shared;

namespace StudyNotes.Api.Controllers;

[Route("api")]
[ApiController]
[Authorize]
public class NotesController : ControllerBase
{
	private readonly INoteService _service;

	public NotesController(INoteService service)
	{
		_service = service;
	}

	[HttpGet("notebooks/{notebookId}/notes")]
	public ActionResult<IEnumerable<NoteReadDto>> GetNotesByNotebookId(int notebookId)
	{
		var notes = _service.GetNotesByNotebookId(notebookId, GetUserId());
		if (notes == null)
		{
			return NotFound();
		}
		return Ok(notes);
	}

	[HttpGet("notes/{id}", Name = "GetNoteById")]
	public ActionResult<NoteReadDto> GetNoteById(int id)
	{
		var note = _service.GetNoteById(id, GetUserId());
		if (note != null)
		{
			return Ok(note);
		}
		return NotFound();
	}

	[HttpGet("notes/search")]
	public ActionResult<IEnumerable<NoteSearchResultDto>> SearchNotes(string text = "", int? pdfId = null)
	{
		var results = _service.SearchNotes(text, pdfId, GetUserId());
		return Ok(results);
	}

	[HttpPost("notebooks/{notebookId}/notes")]
	public ActionResult<NoteReadDto> AddNote(int notebookId, NoteWriteDto request)
	{
		var note = _service.AddNote(notebookId, request, GetUserId());
		if (note == null)
		{
			return NotFound();
		}
		return CreatedAtRoute(nameof(GetNoteById), new { Id = note.Id }, note);
	}

	[HttpPut("notes/{id}")]
	public ActionResult<NoteReadDto> UpdateNote(int id, NoteUpdateDto request)
	{
		var note = _service.UpdateNote(id, request, GetUserId());
		if (note == null)
		{
			return NotFound();
		}
		return Ok(note);
	}

	[HttpDelete("notes/{id}")]
	public ActionResult DeleteNote(int id)
	{
		var isDeleted = _service.DeleteNote(id, GetUserId());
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
