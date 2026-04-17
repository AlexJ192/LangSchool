
using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class CourseDbRepository : ICourseRepository
{
    public Course? FindById(long id)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT id,teacher_id,language,language_level,duration_in_weeks, class_days,start_date,is_online,max_students,status FROM courses WHERE id=@id";
        AddParameter(command, "@id", id);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToCourse(reader) : null;
    }

    public List<Course> FindByTeacherId(long teacherId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT id,teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status FROM courses WHERE teacher_id=@teacherId ORDER BY start_date";
        AddParameter(command, "@teacherId", teacherId);
        var foundCourses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            foundCourses.Add(MapDbRowToCourse(reader));
        }

        return foundCourses;
    }

    public long Insert(Course course)
    {
     using IDbConnection connection = PostgresConnection.CreateConnection();
     using IDbCommand command = connection.CreateCommand();
     command.CommandText ="INSERT INTO courses(teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status) VALUES (@teacherId,@language,@languageLevel,@durationInWeeks,@classDays,@startDate,@isOnline,@maxStudents,@status) RETURNING id";
     AddParameter(command, "@teacherId", course.TeacherId);
     AddParameter(command, "@language", course.Language);
     AddParameter(command, "@languageLevel", course.LanguageLevel.ToString());
     AddParameter(command, "@durationInWeeks", course.DurationInWeeks);
     AddParameter(command, "@classDays", (int)course.ClassDays);
     AddParameter(command, "@startDate", course.StartDate.ToDateTime(TimeOnly.MinValue));
     AddParameter(command, "@isOnline", course.IsOnline);
     AddParameter(command, "@maxStudents", (object?)course.MaxStudents ?? DBNull.Value);
     AddParameter(command, "@status", (int)course.Status);
     
     return Convert.ToInt64(command.ExecuteScalar());
    }

    public bool Update(Course course)
    {
        using  IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText ="UPDATE courses SET language= @language,language_level= @languageLevel,duration_in_weeks= @durationInWeeks,class_days= @classDays,start_date= @startDate,is_online= @isOnline,max_students= @maxStudents,status= @status WHERE id=@id";
        AddParameter(command,"@language", course.Language);
        AddParameter(command, "@languageLevel", course.LanguageLevel.ToString());
        AddParameter(command, "@durationInWeeks", course.DurationInWeeks);
        AddParameter(command, "@classDays", (int)course.ClassDays);
        AddParameter(command, "@startDate", course.StartDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@isOnline", course.IsOnline);
        AddParameter(command, "@maxStudents", (object?)course.MaxStudents ?? DBNull.Value);
        AddParameter(command, "@status", (int)course.Status);
        AddParameter(command,"@id", course.Id);
        int rowsModified=command.ExecuteNonQuery();
        return rowsModified>0;
    }
    public bool Delete(long courseId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText ="DELETE FROM courses WHERE id=@id";
        AddParameter(command, "@id", courseId);
        int rowsDeleted=command.ExecuteNonQuery();
        return rowsDeleted>0;
    }

    public bool Cancel(long courseId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE courses SET status= @status WHERE id=@id";
        AddParameter(command,"@status",(int)CourseStatus.Cancelled);
        AddParameter(command,"@id",courseId);
        int rowsCancelled = command.ExecuteNonQuery();
        return rowsCancelled > 0;
    }

    public int CountOverlappingInPersonCourses(DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM courses WHERE is_online=false AND status!=@cancelled AND id!=@excludeId AND start_date< @endDate AND (start_date+(duration_in_weeks*7))> @startDate AND (class_days & @days)!=0";
        AddParameter(command, "@cancelled", (int)CourseStatus.Cancelled);
        AddParameter(command, "@excludeId", excludeCourseId);
        AddParameter(command, "@startDate", startDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command,"@endDate", endDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command,"@days",(int)days);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool HasScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM courses WHERE teacher_id= @teacherId AND status != @cancelled AND id!= @excludeId AND start_date< @endDate AND (start_date+(duration_in_weeks*7))>@startDate AND (class_days & @days)!=0";
        AddParameter(command, "@teacherId", teacherId);
        AddParameter(command,"@cancelled", (int)CourseStatus.Cancelled);
        AddParameter(command, "@excludeId", excludeCourseId);
        AddParameter(command, "@startDate", startDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@endDate", endDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@days", (int)days);
        return  Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public void ReplaceTeacher(long courseId, long teacherId)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE courses SET teacher_id = @teacher_id WHERE id = @id";
        AddParameter(command, "@id", courseId);
        AddParameter(command, "@teacher_id", teacherId);
        command.ExecuteNonQuery();
    }

    public bool UpdateClassroomCount(int classroomNumber)
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE config SET classroom_count= @classroom_count";
        AddParameter(command, "@classroom_count", classroomNumber);
        return command.ExecuteNonQuery() > 0;
    }

    public int GetTotalClassroomCount()
    {
        using IDbConnection connection = PostgresConnection.CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT classroom_count FROM config LIMIT 1";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Course MapDbRowToCourse(IDataReader reader)
    {
        var languageLevel = Enum.Parse<LanguageLevel>(reader["language_level"].ToString()!);
        var classDays = (ClassDays)Convert.ToInt32(reader["class_days"]);
        var status = (CourseStatus)Convert.ToInt32(reader["status"]);
        DateOnly startDate;
        try
        {
            startDate = (DateOnly)reader["start_date"];
        }
        catch (InvalidCastException)
        {
            startDate = DateOnly.FromDateTime(Convert.ToDateTime(reader["start_date"]));
        }
        
        int? maxStudents = reader["max_students"] == DBNull.Value ? null : Convert.ToInt32(reader["max_students"]);

        return Course.LoadFromDatabase(
            id: Convert.ToInt64(reader["id"]),
            teacherId: Convert.ToInt64(reader["teacher_id"]),
            language: reader["language"].ToString()!,
            languageLevel: languageLevel,
            durationInWeeks: Convert.ToInt32(reader["duration_in_weeks"]),
            classDays: classDays,
            startDate: startDate,
            isOnline: Convert.ToBoolean(reader["is_online"]),
            maxStudents: maxStudents,
            status: status
        );
    }

    private static void AddParameter(IDbCommand command, string name, object value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
    
    public List<Course> GetAvailableCourses()
    {
        List<Course> courses = new List<Course>();
        using IDbConnection connection = PostgresConnection.CreateConnection();

        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT 
                c.id, c.teacher_id, c.language, c.language_level, c.duration_in_weeks,
                c.class_days, c.start_date, c.is_online, c.max_students, c.status
            FROM courses c
            LEFT JOIN course_enrollments ce ON c.id = ce.course_id
            WHERE c.status = 0
            GROUP BY c.id
            HAVING 
            (
                c.max_students IS NULL
                OR COUNT(ce.student_id) < c.max_students
            )
            AND c.start_date >= CURRENT_DATE + INTERVAL '7 days';";

        using IDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            courses.Add(MapDbRowToCourse(reader));
        }
        /*while (reader.Read())
        {
            long id = reader.GetInt64(reader.GetOrdinal("id"));
            long teacherId = reader.GetInt64(reader.GetOrdinal("teacher_id"));
            string language = reader.GetString(reader.GetOrdinal("language"));
        
            LanguageLevel languageLevel = (LanguageLevel)reader.GetInt32(reader.GetOrdinal("language_level"));
            ClassDays classDays = (ClassDays)reader.GetInt32(reader.GetOrdinal("class_days"));
            CourseStatus status = (CourseStatus)reader.GetInt32(reader.GetOrdinal("status"));

            int duration = reader.GetInt32(reader.GetOrdinal("duration_in_weeks"));
        
            DateTime startDateTime = reader.GetDateTime(reader.GetOrdinal("start_date"));
            DateOnly startDate = DateOnly.FromDateTime(startDateTime);

            bool isOnline = reader.GetBoolean(reader.GetOrdinal("is_online"));
        
            int ordinalMax = reader.GetOrdinal("max_students");
            int? maxStudents = reader.IsDBNull(ordinalMax)
                ? null : reader.GetInt32(ordinalMax);

            Course course = Course.LoadFromDatabase(
                id, teacherId, language, languageLevel, duration,
                classDays, startDate, isOnline, maxStudents, status
            );

            courses.Add(course);
        }*/

        return courses;
    }
}