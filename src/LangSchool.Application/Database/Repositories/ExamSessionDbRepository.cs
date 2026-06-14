using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ExamSessionDbRepository : BaseRepository,IExamSessionDbRepository
{
    public ExamSession GetById(long id)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """SELECT id, teacher_id, language, language_level, exam_datetime, max_students, status FROM exam_sessions WHERE id = @id """;
        AddParameter(command, "@id", id);

        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapExamSession(reader) : throw new InvalidOperationException($"Ispitni termin sa ID-jem {id} nije pronađen.");
    }
    public List<ExamSession> GetByTeacherId(long teacherId)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """SELECT id, teacher_id, language, language_level, exam_datetime, max_students, status FROM exam_sessions WHERE teacher_id = @teacherId ORDER BY exam_datetime """;
        AddParameter(command, "@teacherId", teacherId);

        using IDataReader reader = command.ExecuteReader();
        var sessions = new List<ExamSession>();
        while (reader.Read())
        {
            sessions.Add(MapExamSession(reader));
        }

        return sessions;
    }
    public List<ExamSession> GetAllSessions()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText="""SELECT id, teacher_id, language, language_level, exam_datetime, max_students, status FROM exam_sessions ORDER BY exam_datetime """;
        using IDataReader reader = command.ExecuteReader();
        var sessions = new List<ExamSession>();
        while (reader.Read())
        {
            sessions.Add(MapExamSession(reader));
        }

        return sessions;
    }
    public int GetEnrollmentCount(long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText="SELECT COUNT(*) FROM exam_enrollments WHERE exam_id = @examId";
        AddParameter(command, "@examId", examId);
        return Convert.ToInt32(command.ExecuteScalar());
    }
    public long Insert(ExamSession examSession)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """INSERT INTO exam_sessions (teacher_id, language, language_level, exam_datetime, max_students, status) VALUES (@teacherId, @language, @languageLevel, @examDateTime, @maxStudents, @status) RETURNING id""";

        AddParameter(command, "@teacherId", examSession.TeacherId);
        AddParameter(command, "@language", examSession.Language);
        AddParameter(command, "@languageLevel", examSession.LanguageLevel.ToString());
        AddParameter(command, "@examDateTime", examSession.ExamDateTime);
        AddParameter(command, "@maxStudents", examSession.MaxStudents);
        AddParameter(command, "@status", (int)examSession.Status);

        object? result = command.ExecuteScalar();
        if (result is null || result == DBNull.Value) throw new InvalidOperationException("Neuspešno čuvanje ispitnog termina.");
        
        return Convert.ToInt64(result);
    }
    public int Update(ExamSession examSession)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """UPDATE exam_sessions SET teacher_id = @teacherId,language = @language,language_level = @languageLevel,exam_datetime = @examDateTime,max_students = @maxStudents,status = @status WHERE id = @id """;

        AddParameter(command, "@id", examSession.Id);
        AddParameter(command, "@teacherId", examSession.TeacherId);
        AddParameter(command, "@language", examSession.Language);
        AddParameter(command, "@languageLevel", examSession.LanguageLevel.ToString());
        AddParameter(command, "@examDateTime", examSession.ExamDateTime);
        AddParameter(command, "@maxStudents", examSession.MaxStudents);
        AddParameter(command, "@status", (int)examSession.Status);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0) throw new InvalidOperationException($"Ispitni termin sa ID-jem {examSession.Id} nije pronađen.");
        

        return affectedRows;
    }
    public int Delete(long id)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """DELETE FROM exam_sessions WHERE id = @id """;
        AddParameter(command, "@id", id);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0) throw new InvalidOperationException($"Ispitni termin sa ID-jem {id} nije pronađen.");
        
        return affectedRows;
    }
    public bool HasOverlappingSessions(DateTime start, DateTime end, long? excludeSessionId = null)
    {
        using IDbConnection connection = CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """SELECT COUNT(*) FROM exam_sessions WHERE exam_datetime < @end AND (exam_datetime + INTERVAL '4 hours') > @start """;
        AddParameter(command, "@start", start);
        AddParameter(command, "@end", end);

        if (excludeSessionId.HasValue)
        {
            command.CommandText += " AND id != @excludeSessionId";
            AddParameter(command, "@excludeSessionId", excludeSessionId.Value);
        }

        object? result = command.ExecuteScalar();
        if (result is null || result == DBNull.Value) throw new InvalidOperationException("Neuspešna provera preklapanja ispitnih termina.");

        return Convert.ToInt32(result) > 0;
    }
    public void UndoTeacher(long examId) {
        using IDbConnection connection = CreateConnection();
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE exam_sessions SET teacher_id = null WHERE id = @id";
        AddParameter(command, "@id", examId);
        command.ExecuteNonQuery();
    }
    public static ExamSession MapExamSession(IDataRecord row)
    {
        return new ExamSession(
            id: Convert.ToInt64(row["id"]),
            teacherId: row["teacher_id"] == DBNull.Value ? 0 : Convert.ToInt64(row["teacher_id"]),
            language: Convert.ToString(row["language"])!,
            languageLevel: Enum.Parse<LanguageLevel>(Convert.ToString(row["language_level"])!),
            examDateTime: Convert.ToDateTime(row["exam_datetime"]),
            maxStudents: Convert.ToInt32(row["max_students"]),
            status: (ExamSessionStatus)Convert.ToInt32(row["status"]));
    }
}
