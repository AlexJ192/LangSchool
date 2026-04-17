using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;


namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository : Subject, IUserRepository
{
    public UserDbRepository() {}
    
    private static DateTime ConvertToDateTime(object value)
    {
        if (value == null || value == DBNull.Value)
            return DateTime.MinValue;

        if (value is DateOnly dateOnly)
            return dateOnly.ToDateTime(TimeOnly.MinValue);

        if (value is DateTime dateTime)
            return dateTime;

        return Convert.ToDateTime(value);
    }
    private static User MapDbRowToUser(IDataRecord reader)
    {
        return new User(Convert.ToInt64(reader["id"]), reader["name"].ToString(), reader["surname"].ToString(), (Gender)Convert.ToInt32(reader["gender"]),
            ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString(), (Role) Convert.ToInt32(reader["role"]));
    }
    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
    
    public (long Id, Role Role)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id, role FROM users WHERE email = @email AND password = @password";

        AddParameter(command, "@email", email);
        AddParameter(command, "@password", password);
        
        using IDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            long id = Convert.ToInt64(reader["id"]);
            Role role = (Role)Convert.ToInt32(reader["role"]);
            return (id, role);
        }

        return null;
    }
    
    public int Delete(long userId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE users
            SET role = 3
            WHERE id = @userId";
        
        AddParameter(command, "@userId", userId);
        
        int rowsAffected = command.ExecuteNonQuery();
        return rowsAffected;
    }
    
    public int Update(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "Value cannot be null");
        }
        
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE users
            SET email = @email,
                password = @password,
                name = @name,
                surname = @surname,
                gender = @gender,
                birthday = @birthDay,
                phone_number = @phoneNumber,
                role = @role
            WHERE id = @userId;";
        
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@birthDay", user.BirthDay);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        AddParameter(command, "@role", (int)user.Role);
        AddParameter(command, "@userId", user.Id);

        int rowsAffected = (int)command.ExecuteNonQuery();
        return rowsAffected;

        /*User updatedUser = new User(user.Id, user.Username, user.Password, user.Name, user.Surname, user.BirthDay, user.Gender, user.PhoneNumber);

        NotifyObservers();

        return updatedUser;*/
    }
    public long Insert(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO users (email, password, name, surname, birthday, gender, phone_number)
            VALUES (@email, @password, @name, @surname, @birthDay, @gender, @phoneNumber)
            RETURNING id;";
        
        AddParameter(command, "@email", user.EmailAddress);
        AddParameter(command, "@password", user.Password);
        AddParameter(command, "@name", user.Name);
        AddParameter(command, "@surname", user.Surname);
        AddParameter(command, "@birthDay", user.BirthDay);
        AddParameter(command, "@gender", (int)user.Gender);
        AddParameter(command, "@phoneNumber", user.PhoneNumber);
        
        long id = Convert.ToInt64(command.ExecuteScalar());

        NotifyObservers();

        return id;
    }
    
    public User? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
            
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users WHERE id = @userId";
        AddParameter(command, "@userId", id);

        IDataReader reader = command.ExecuteReader();
        
        User user = null;
        
        while (reader.Read())
        {
            // Kreiramo User objekat samo jednom (prvi red)
            if (user == null)
            {
                // Indeksi kolona odgovaraju redosledu u SELECT listi (0-based)
                long userId = reader.GetInt64(reader.GetOrdinal("id"));
                string email = reader.GetString(reader.GetOrdinal("email"));
                string password = reader.GetString(reader.GetOrdinal("password"));
                string name = reader.GetString(reader.GetOrdinal("name"));
                string surname = reader.GetString(reader.GetOrdinal("surname"));
                DateTime birthDay = reader.GetDateTime(reader.GetOrdinal("birthday"));
                Gender gender = (Gender)reader.GetInt32(reader.GetOrdinal("gender"));
                string phoneNumber = reader.GetString(reader.GetOrdinal("phone_number"));
                Role role = (Role)reader.GetInt32(reader.GetOrdinal("role"));

                user = new User(userId, name, surname, gender, birthDay, phoneNumber, email, password, role);

                return user;
            }
        }

        return null;
    }
    
    public long? GetIdByCredentials(string email, string password)
    {
        // using blok automatski zatvara konekciju na kraju bloka u kom je pozvan
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id FROM users WHERE email = @email AND password = @password";

        // Parametrizovani upiti sprečavaju SQL injection napade
        AddParameter(command, "@email", email);
        AddParameter(command, "@password", password);

        // ExecuteScalar vraća prvu kolonu prvog reda (id u ovom slučaju)
        object? result = command.ExecuteScalar();

        if (result != null)
        {
            return Convert.ToInt64(result);
        }

        return null;
    }

    public bool EmailExists(string email)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        connection.Open();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
        SELECT EXISTS (
            SELECT 1 FROM users WHERE email = @email
        )";

        AddParameter(command, "@email", email);

        bool exists = (bool)command.ExecuteScalar();
        return exists;
    }
    
    
    public User? GetWithPosts(long userId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        // LEFT JOIN vraća korisnika čak i ako nema objave
        // Rezultat: ako korisnik ima 3 objave, dobijamo 3 reda sa istim korisnikom
        command.CommandText = @"
            SELECT u.id, u.email, u.gender, u.password, u.name, u.surname, u.birthday, u.phone_number, u.role,
                   p.id AS post_id, p.title, p.content, p.created_at
            FROM users u
            LEFT JOIN posts p ON u.id = p.user_id
            WHERE u.id = 12;";

        IDbDataParameter userIdParam = command.CreateParameter();
        userIdParam.ParameterName = "@userId";
        userIdParam.Value = userId;
        command.Parameters.Add(userIdParam);

        // ExecuteReader vraća IDataReader za čitanje više redova
        using IDataReader reader = command.ExecuteReader();

        User? user = null;

        // RED predstavlja jedan horizontalni red u tabeli rezultata SQL upita
        // Primer: Korisnik "Ana" sa 2 objave vraća 2 REDA:
        //   Red 1: [Ana, Anić, 1998-08-22, Post1_id, "Naslov 1", "Sadržaj 1", 2024-01-16]
        //   Red 2: [Ana, Anić, 1998-08-22, Post2_id, "Naslov 2", "Sadržaj 2", 2024-01-19]
        // Reader je kao kursor koji ide red-po-red odozgo nadole
        // Svaki reader.Read() pomera kursor na sledeći red i vraća true dok god ima redova
        while (reader.Read())
        {
            // Kreiramo User objekat samo jednom (prvi red)
            if (user == null)
            {
                Gender gender= Enum.Parse<Gender>(reader["gender"].ToString());
                user = new User(Convert.ToInt64(reader["id"]), reader["name"].ToString(), reader["surname"].ToString(), (Gender)Convert.ToInt32(reader["gender"]),
                    ConvertToDateTime(reader["birthday"]), reader["phone_number"].ToString(), reader["email"].ToString(), reader["password"].ToString(), (Role) Convert.ToInt32(reader["role"]));
            }

            // IsDBNull proverava da li je vrednost NULL u bazi
            // Ako korisnik nema objave, post_id će biti NULL
            if (reader.IsDBNull(9)) continue;

            long postId = Convert.ToInt64(reader["post_id"]);
            string title = Convert.ToString(reader["title"]);
            string content = Convert.ToString(reader["content"]);
            DateTime createdAt = Convert.ToDateTime(reader["created_at"]);

            Post post = new Post(postId, title, content, createdAt);
            // AddPost metoda povezuje objavu sa korisnikom
            user.AddPost(post);
        }

        return user;
    }
}
