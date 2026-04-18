using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IUserRepository
{
    (long Id, Role Role)? AuthenticateUser(string email, string password);
    long Insert(User user);
    int Update(User user);
    int Delete(long userId);
    User? GetById(long id);
    bool EmailExists(string email);

}