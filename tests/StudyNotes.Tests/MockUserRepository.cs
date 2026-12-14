using StudyNotes.Api.Models;
using StudyNotes.Api.Repositories;

namespace StudyNotes.Tests;

public class MockUserRepository : IUserRepository
{
	private readonly List<User> _users = new List<User>();

	public User? GetUserByEmail(string email)
	{
		return _users.FirstOrDefault(u => u.Email == email);
	}

	public void AddUser(User user)
	{
		user.Id = _users.Count + 1;
		_users.Add(user);
	}

	public int SaveChanges()
	{
		return 0;
	}
}