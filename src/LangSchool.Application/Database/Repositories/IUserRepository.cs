using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IUserRepository
{
    (long Id, Role Role)? AuthenticateUser(string email, string password);
    
    // Returns number of rows affected in the db
    int Delete(long userId);
    int Update(User user);
    
    long Insert(User user);
    User? GetById(long id);
    long? GetIdByCredentials(string email, string password);
    User? GetWithPosts(long userId);
    bool EmailExists(string email);

}