namespace LangSchool.Application.Services;

public class Injector
{
    private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
    {
        //{ typeof(IUserRepository), new UserFileRepository() },
        //{ typeof(IUserService), new UserService(new UserFileRepository()) },
        // Add more implementations here
    };

    public static T CreateInstance<T>()
    {
        Type type = typeof(T);

        if (_implementations.ContainsKey(type))
        {
            return (T)_implementations[type];
        }

        throw new ArgumentException($"No implementation found for type {type}");
    }
}