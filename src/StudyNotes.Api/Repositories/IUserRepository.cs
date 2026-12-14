using StudyNotes.Api.Models;

namespace StudyNotes.Api.Repositories;

public interface IUserRepository
{
	User? GetUserByEmail(string email);
	void AddUser(User user);
	int SaveChanges();
}