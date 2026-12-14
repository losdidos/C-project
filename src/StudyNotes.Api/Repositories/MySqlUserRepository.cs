using StudyNotes.Api.Data;
using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public class MySqlUserRepository : IUserRepository
{
	private readonly StudyNotesContext _context;

	public MySqlUserRepository(StudyNotesContext context)
	{
		_context = context;
	}

	public User? GetUserByEmail(string email)
	{
		return _context.Users.FirstOrDefault(u => u.Email == email);
	}

	public void AddUser(User user)
	{
		_context.Users.Add(user);
	}

	public int SaveChanges()
	{
		return _context.SaveChanges();
	}
}