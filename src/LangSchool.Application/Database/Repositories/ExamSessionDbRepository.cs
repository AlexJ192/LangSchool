using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ExamSessionDbRepository : IExamSessionDbRepository
{
    public ExamSession FindById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              SELECT id, teacher_id, language, language_level, exam_datetime, max_students, status
                              FROM exam_sessions
                              WHERE id = @id
                              """;
        AddParameter(command, "@id", id);

        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapExamSession(reader) : throw new InvalidOperationException($"Ispitni termin sa ID-jem {id} nije pronađen.");
    }

    public List<ExamSession> FindByTeacherId(long teacherId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              SELECT id, teacher_id, language, language_level, exam_datetime, max_students, status
                              FROM exam_sessions
                              WHERE teacher_id = @teacherId
                              ORDER BY exam_datetime
                              """;
        AddParameter(command, "@teacherId", teacherId);

        using IDataReader reader = command.ExecuteReader();
        var sessions = new List<ExamSession>();
        while (reader.Read())
        {
            sessions.Add(MapExamSession(reader));
        }

        return sessions;
    }

    public List<ExamSession> FindAvailableSessions()
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
        SELECT 
            es.id,
            es.teacher_id,
            es.language,
            es.language_level,
            es.exam_datetime,
            es.max_students,
            es.status,
            COUNT(ee.student_id) AS enrolled_students
            FROM exam_sessions es
            LEFT JOIN exam_enrollments ee 
                ON es.id = ee.exam_id
            WHERE 
                es.status = 0
            AND es.exam_datetime >= CURRENT_TIMESTAMP + INTERVAL '1 month'
            GROUP BY 
                es.id, es.teacher_id, es.language, es.language_level,
                es.exam_datetime, es.max_students
            HAVING 
                COUNT(ee.student_id) < es.max_students
            ORDER BY es.exam_datetime;
        ";

        using IDataReader reader = command.ExecuteReader();
        var sessions = new List<ExamSession>();
        while (reader.Read())
        {
            sessions.Add(MapExamSession(reader));
        }

        return sessions;
    }

    public long Insert(ExamSession examSession)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              INSERT INTO exam_sessions (teacher_id, language, language_level, exam_datetime, max_students, status)
                              VALUES (@teacherId, @language, @languageLevel, @examDateTime, @maxStudents, @status)
                              RETURNING id
                              """;

        AddParameter(command, "@teacherId", examSession.TeacherId);
        AddParameter(command, "@language", examSession.Language);
        AddParameter(command, "@languageLevel", examSession.LanguageLevel.ToString());
        AddParameter(command, "@examDateTime", examSession.ExamDateTime);
        AddParameter(command, "@maxStudents", examSession.MaxStudents);
        AddParameter(command, "@status", (int)examSession.Status);

        object? result = command.ExecuteScalar();
        if (result is null || result == DBNull.Value)
        {
            throw new InvalidOperationException("Neuspešno čuvanje ispitnog termina.");
        }

        return Convert.ToInt64(result);
    }

    public void Update(ExamSession examSession)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              UPDATE exam_sessions
                              SET teacher_id = @teacherId,
                                  language = @language,
                                  language_level = @languageLevel,
                                  exam_datetime = @examDateTime,
                                  max_students = @maxStudents,
                                  status = @status
                              WHERE id = @id
                              """;

        AddParameter(command, "@id", examSession.Id);
        AddParameter(command, "@teacherId", examSession.TeacherId);
        AddParameter(command, "@language", examSession.Language);
        AddParameter(command, "@languageLevel", examSession.LanguageLevel.ToString());
        AddParameter(command, "@examDateTime", examSession.ExamDateTime);
        AddParameter(command, "@maxStudents", examSession.MaxStudents);
        AddParameter(command, "@status", (int)examSession.Status);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"Ispitni termin sa ID-jem {examSession.Id} nije pronađen.");
        }
    }

    public void Delete(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              DELETE FROM exam_sessions
                              WHERE id = @id
                              """;
        AddParameter(command, "@id", id);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"Ispitni termin sa ID-jem {id} nije pronađen.");
        }
    }

    public bool HasOverlappingSessions(DateTime start, DateTime end, long? excludeSessionId = null)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();

        IDbCommand command = connection.CreateCommand();
        command.CommandText = """
                              SELECT COUNT(*)
                              FROM exam_sessions
                              WHERE exam_datetime < @end
                                AND (exam_datetime + INTERVAL '4 hours') > @start
                              """;
        AddParameter(command, "@start", start);
        AddParameter(command, "@end", end);

        if (excludeSessionId.HasValue)
        {
            command.CommandText += " AND id != @excludeSessionId";
            AddParameter(command, "@excludeSessionId", excludeSessionId.Value);
        }

        object? result = command.ExecuteScalar();
        if (result is null || result == DBNull.Value)
        {
            throw new InvalidOperationException("Neuspešna provera preklapanja ispitnih termina.");
        }

        return Convert.ToInt32(result) > 0;
    }

    private static ExamSession MapExamSession(IDataRecord row)
    {
        return new ExamSession(
            id: Convert.ToInt64(row["id"]),
            teacherId: Convert.ToInt64(row["teacher_id"]),
            language: Convert.ToString(row["language"])!,
            languageLevel: Enum.Parse<LanguageLevel>(Convert.ToString(row["language_level"])!),
            examDateTime: Convert.ToDateTime(row["exam_datetime"]),
            maxStudents: Convert.ToInt32(row["max_students"]),
            status: (ExamSessionStatus)Convert.ToInt32(row["status"]));
    }

    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
