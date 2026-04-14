using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Observer;


namespace LangSchool.Application.Database.Repositories;

public class UserDbRepository : Subject
{
    public UserDbRepository() {}

    public (long Id, Role Role)? AuthenticateUser(string email, string password)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id, role FROM users WHERE email = @email AND password = @password";

        IDbDataParameter emailParam = command.CreateParameter();
        emailParam.ParameterName = "@email";
        emailParam.Value = email;
        command.Parameters.Add(emailParam);

        IDbDataParameter passwordParam = command.CreateParameter();
        passwordParam.ParameterName = "@password";
        passwordParam.Value = password;
        command.Parameters.Add(passwordParam);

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
        
        IDbDataParameter idParam = CreateDataParameter(command, "@userId", userId);
        
        command.Parameters.Add(idParam);
        
        int rowsAffected = command.ExecuteNonQuery();
        return rowsAffected;
    }
    
    private IDbDataParameter CreateDataParameter(IDbCommand command, string parameterName, object value)
    {
        IDbDataParameter param = command.CreateParameter();
        param.ParameterName = parameterName;
        param.Value = value;
        return param;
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
                birthday = @birthDay,
                phone_number = @phoneNumber
            WHERE id = @userId";
        
        IDbDataParameter emailAddressParam = CreateDataParameter(command, "@email", user.EmailAddress);
        IDbDataParameter passwordParam = CreateDataParameter(command, "@password", user.Password);
        IDbDataParameter nameParam = CreateDataParameter(command, "@name", user.Name);
        IDbDataParameter surnameParam = CreateDataParameter(command, "@surname", user.Surname);
        IDbDataParameter birthDayParam = CreateDataParameter(command, "@birthDay", user.BirthDay);
        IDbDataParameter phoneNumberParam = CreateDataParameter(command, "@phoneNumber", user.PhoneNumber);
        IDbDataParameter idParam = CreateDataParameter(command, "@userId", user.Id);

        command.Parameters.Add(emailAddressParam);
        command.Parameters.Add(passwordParam);
        command.Parameters.Add(nameParam);
        command.Parameters.Add(surnameParam);
        command.Parameters.Add(birthDayParam);
        command.Parameters.Add(phoneNumberParam);
        command.Parameters.Add(idParam);

        int rowsAffected = (int)command.ExecuteNonQuery();
        return rowsAffected;

        /*User updatedUser = new User(user.Id, user.Username, user.Password, user.Name, user.Surname, user.BirthDay, user.Gender, user.PhoneNumber);

        NotifyObservers();

        return updatedUser;*/
    }
    public User CreateStudentUser(User user)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO users (email, password, name, surname, birthday, gender, phone_number)
            VALUES (@email, @password, @name, @surname, @birthDay, @gender, @phoneNumber)
            RETURNING id";
        
        IDbDataParameter emailParam = CreateDataParameter(command, "@email", user.EmailAddress);
        IDbDataParameter passwordParam = CreateDataParameter(command, "@password", user.Password);
        IDbDataParameter nameParam = CreateDataParameter(command, "@name", user.Name);
        IDbDataParameter surnameParam = CreateDataParameter(command, "@surname", user.Surname);
        IDbDataParameter birthDayParam = CreateDataParameter(command, "@birthDay", user.BirthDay);
        IDbDataParameter genderParam = CreateDataParameter(command, "@gender", (int)user.Gender);
        IDbDataParameter phoneNumberParam = CreateDataParameter(command, "@phoneNumber", user.PhoneNumber);
        
        command.Parameters.Add(emailParam);
        command.Parameters.Add(passwordParam);
        command.Parameters.Add(nameParam);
        command.Parameters.Add(surnameParam);
        command.Parameters.Add(birthDayParam);
        command.Parameters.Add(genderParam);
        command.Parameters.Add(phoneNumberParam);
        
        long id = Convert.ToInt64(command.ExecuteScalar());

        User createdUser = new User(id, user.EmailAddress, user.Password, user.Name, user.Surname, user.BirthDay, user.Gender, user.PhoneNumber);

        NotifyObservers();

        return createdUser;
    }
    
    public User? GetById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();;
            
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users WHERE id = @userId";
        command.Parameters.Add(CreateDataParameter(command, "@userId", id));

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
                DateTime birthday = reader.GetDateTime(reader.GetOrdinal("birthday"));
                Gender gender = (Gender)reader.GetInt32(reader.GetOrdinal("gender"));
                string phoneNumber = reader.GetString(reader.GetOrdinal("phone_number"));
                int role = reader.GetInt32(reader.GetOrdinal("role"));

                user = new User(userId, email, password, name, surname, birthday, gender, phoneNumber);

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
        IDbDataParameter emailParam = command.CreateParameter();
        emailParam.ParameterName = "@email";
        emailParam.Value = email;
        command.Parameters.Add(emailParam);

        IDbDataParameter passwordParam = command.CreateParameter();
        passwordParam.ParameterName = "@password";
        passwordParam.Value = password;
        command.Parameters.Add(passwordParam);

        // ExecuteScalar vraća prvu kolonu prvog reda (id u ovom slučaju)
        object? result = command.ExecuteScalar();

        if (result != null)
        {
            return Convert.ToInt64(result);
        }

        return null;
    }

    public User? GetWithPosts(long userId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        // LEFT JOIN vraća korisnika čak i ako nema objave
        // Rezultat: ako korisnik ima 3 objave, dobijamo 3 reda sa istim korisnikom
        command.CommandText = @"
            SELECT u.id, u.email, u.password, u.name, u.surname, u.birthday,
                   p.id AS post_id, p.title, p.content, p.created_at
            FROM users u
            LEFT JOIN posts p ON u.id = p.user_id
            WHERE u.id = @userId";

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
                // Indeksi kolona odgovaraju redosledu u SELECT listi (0-based)
                long id = reader.GetInt64(0);
                string email = reader.GetString(1);
                string password = reader.GetString(2);
                string name = reader.GetString(3);
                string surname = reader.GetString(4);
                DateTime birthday = reader.GetDateTime(5);

                user = new User(id, email, password, name, surname, birthday);
            }

            // IsDBNull proverava da li je vrednost NULL u bazi
            // Ako korisnik nema objave, post_id će biti NULL
            if (reader.IsDBNull(6)) continue;

            long postId = reader.GetInt64(6);
            string title = reader.GetString(7);
            string content = reader.GetString(8);
            DateTime createdAt = reader.GetDateTime(9);

            Post post = new Post(postId, title, content, createdAt);
            // AddPost metoda povezuje objavu sa korisnikom
            user.AddPost(post);
        }

        return user;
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

        IDbDataParameter param = CreateDataParameter(command, "@email", email);
        command.Parameters.Add(param);

        bool exists = (bool)command.ExecuteScalar();
        return exists;
    }
}
