
using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class CourseDbRepository : BaseRepository,ICourseRepository
{
    public Course? GetById(long id)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = "SELECT id,teacher_id,language,language_level,duration_in_weeks, class_days,start_date,is_online,max_students,status FROM courses WHERE id=@id";
        AddParameter(command, "@id", id);
        using IDataReader reader = command.ExecuteReader();
        return reader.Read() ? MapDbRowToCourse(reader) : null;
    }

    public List<Course> GetByTeacherId(long teacherId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT id,teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status FROM courses WHERE teacher_id=@teacherId ORDER BY start_date";
        AddParameter(command, "@teacherId", teacherId);
        var foundCourses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            foundCourses.Add(MapDbRowToCourse(reader));
        }

        return foundCourses;
    }

    public List<Course> GetAllCourses()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText="SELECT id,teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status FROM courses ORDER BY start_date";
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(MapDbRowToCourse(reader));
        }
        return courses;
    }

    public long Insert(Course course)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO courses(teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status) VALUES (@teacherId,@language,@languageLevel,@durationInWeeks,@classDays,@startDate,@isOnline,@maxStudents,@status) RETURNING id";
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

    public int Update(Course course)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE courses SET language= @language,language_level= @languageLevel,duration_in_weeks= @durationInWeeks,class_days= @classDays,start_date= @startDate,is_online= @isOnline,max_students= @maxStudents,status= @status WHERE id=@id";
        AddParameter(command, "@language", course.Language);
        AddParameter(command, "@languageLevel", course.LanguageLevel.ToString());
        AddParameter(command, "@durationInWeeks", course.DurationInWeeks);
        AddParameter(command, "@classDays", (int)course.ClassDays);
        AddParameter(command, "@startDate", course.StartDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@isOnline", course.IsOnline);
        AddParameter(command, "@maxStudents", (object?)course.MaxStudents ?? DBNull.Value);
        AddParameter(command, "@status", (int)course.Status);
        AddParameter(command, "@id", course.Id);
        return command.ExecuteNonQuery();
    }
    public int Delete(long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM courses WHERE id=@id";
        AddParameter(command, "@id", courseId);
        return command.ExecuteNonQuery();
    }

    public int Cancel(long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE courses SET status= @status WHERE id=@id";
        AddParameter(command, "@status", (int)CourseStatus.Cancelled);
        AddParameter(command, "@id", courseId);
        return command.ExecuteNonQuery();
    }

    public int GetEnrollmentCount(long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM course_enrollments WHERE course_id=@courseId";
        AddParameter(command, "@courseId", courseId);
        return Convert.ToInt32(command.ExecuteScalar());
    }
    

    public void ReplaceTeacher(long courseId, long teacherId)
    {
        using IDbConnection connection = CreateConnection();
        IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE courses SET teacher_id = @teacher_id WHERE id = @id";
        AddParameter(command, "@id", courseId);
        AddParameter(command, "@teacher_id", teacherId);
        command.ExecuteNonQuery();
    }

    public int UpdateClassroomCount(int classroomNumber)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE config SET classroom_count= @classroom_count";
        AddParameter(command, "@classroom_count", classroomNumber);
        return command.ExecuteNonQuery() ;
    }

    public int GetTotalClassroomCount()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT classroom_count FROM config LIMIT 1";
        return Convert.ToInt32(command.ExecuteScalar());
    }
    
    public static Course MapDbRowToCourse(IDataReader reader)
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

        return Course.LoadFromDatabase(id: Convert.ToInt64(reader["id"]), teacherId: Convert.ToInt64(reader["teacher_id"]), language: reader["language"].ToString()!, languageLevel: languageLevel, durationInWeeks: Convert.ToInt32(reader["duration_in_weeks"]), classDays: classDays, startDate: startDate, isOnline: Convert.ToBoolean(reader["is_online"]), maxStudents: maxStudents, status: status);
    }
    
    public void UpdateStatusAutomatically()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"
            UPDATE courses
            SET status =
                CASE
                    WHEN CURRENT_DATE < start_date THEN @scheduledStatus
                    WHEN CURRENT_DATE >= start_date
                         AND CURRENT_DATE < start_date + (duration_in_weeks * 7)
                        THEN @activeStatus
                    ELSE @closingStatus
                END
            WHERE status <> @cancelledStatus;
        ";

        AddParameter(command, "@scheduledStatus", CourseStatus.Scheduled);
        AddParameter(command, "@activeStatus", CourseStatus.Active);
        AddParameter(command, "@closingStatus", CourseStatus.Closing);
        AddParameter(command, "@cancelledStatus", CourseStatus.Cancelled);

        command.ExecuteNonQuery();
    }
}