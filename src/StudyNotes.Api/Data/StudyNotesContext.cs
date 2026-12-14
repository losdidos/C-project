using Microsoft.EntityFrameworkCore;
using StudyNotes.Api.Models;

namespace StudyNotes.Api.Data;

public class StudyNotesContext : DbContext
{
	public StudyNotesContext(DbContextOptions<StudyNotesContext> opt) : base(opt)
	{
	}

	public DbSet<Pdf> Pdfs { get; set; }
	public DbSet<Notebook> Notebooks { get; set; }
	public DbSet<Note> Notes { get; set; }
	public DbSet<User> Users { get; set; }
}
