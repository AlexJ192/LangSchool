using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IUserRepository
{
    (long Id, Role Role, bool IsDeleted, bool IsBlocked)? AuthenticateUser(string email, string password);
    long Insert(User user);
    int Update(User user);
    int Delete(long userId);
    bool EmailExists(string email);
}