using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Application.Database.Repositories;

public class CourseEnrollmentDbRepository:BaseRepository,ICourseEnrollmentRepository
{
    public bool IsStudentEnrolledInCourse(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@courseId",courseId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM exam_enrollments WHERE student_id = @studentId AND exam_id = @examId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@examId",examId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
        
    }

    public void RequestCourseEnrollment(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO course_enrollments (student_id, course_id, status, request_date) VALUES (@studentId, @courseId, @status, @requestDate) ON CONFLICT (student_id, course_id) DO UPDATE SET status = @status, request_date = @requestDate, rejection_reason = NULL";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@courseId",courseId);
        AddParameter(command,"@status",(int)EnrollmentStatus.Pending);
        AddParameter(command,"@requestDate",DateTime.Now);
        command.ExecuteNonQuery();
    }
    
    public void CancelEnrollmentRequest(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @status WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)EnrollmentStatus.Withdrawn);
        command.ExecuteNonQuery();
    }
    
    public EnrollmentStatus? GetEnrollmentStatus(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT status FROM course_enrollments WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        return command.ExecuteScalar() != null ? (EnrollmentStatus)Convert.ToInt32(command.ExecuteScalar()) : null;
    }
    
    public bool HasActiveCourse(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) > 0 FROM course_enrollments ce JOIN courses c ON ce.course_id = c.id WHERE ce.student_id = @studentId AND ce.status = @acceptedStatus AND ce.is_deleted= false AND c.status IN (@activeStatus, @scheduledStatus) AND c.start_date <= CURRENT_DATE AND (c.start_date + (c.duration_in_weeks * 7)) >= CURRENT_DATE";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@activeStatus", (int)CourseStatus.Active);
        AddParameter(command, "@scheduledStatus", (int)CourseStatus.Scheduled);
        return Convert.ToBoolean(command.ExecuteScalar());
    }
    
    public List<Course> GetActiveCourses(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id = @studentId AND ce.status = @acceptedStatus AND ce.is_deleted = false AND c.status IN (@activeStatus, @scheduledStatus) AND c.start_date <= CURRENT_DATE AND (c.start_date + (c.duration_in_weeks * 7)) >= CURRENT_DATE";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@activeStatus", (int)CourseStatus.Active);
        AddParameter(command, "@scheduledStatus", (int)CourseStatus.Scheduled);
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(CourseDbRepository.MapDbRowToCourse(reader));
        }
        return courses;
    }
    
    public void RejectOverlappingRequests(long studentId, DateOnly startDate, DateOnly endDate, long excludeCourseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @rejectedStatus, rejection_reason = @reason FROM courses c WHERE course_enrollments.course_id = c.id AND course_enrollments.student_id = @studentId AND course_enrollments.status = @pendingStatus AND c.id != @excludeCourseId AND c.start_date < @endDate AND (c.start_date + (c.duration_in_weeks * 7)) > @startDate";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@rejectedStatus", (int)EnrollmentStatus.Rejected);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);
        AddParameter(command, "@excludeCourseId", excludeCourseId);
        AddParameter(command, "@startDate", startDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@endDate", endDate.ToDateTime(TimeOnly.MinValue));
        AddParameter(command, "@reason", "Zahtev odbijen, jer ste prihvaćeni na drugi kurs u istom vremenskom periodu.");
        command.ExecuteNonQuery();
    }

    public void DeleteStudentEnrollment(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET is_deleted = true, status= @deletedStatus WHERE student_id= @studentId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@deletedStatus", (int)EnrollmentStatus.Deleted);
        command.ExecuteNonQuery();
    }

    public List<Course> GetCourseHistory(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id= @studentId AND ce.status= @acceptedStatus AND (c.status= @completedStatus OR ce.is_deleted= true) ORDER BY c.start_date DESC";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)EnrollmentStatus.Completed);
        var courses=new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(CourseDbRepository.MapDbRowToCourse(reader));
        }
        return courses;
    }
    
    public void AcceptStudent(long studentId, long courseId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @status WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)EnrollmentStatus.Accepted);
        command.ExecuteNonQuery();
    }
    
    public void RejectStudent(long studentId, long courseId, string reason)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
    
        command.CommandText = @"UPDATE course_enrollments SET status = @status, rejection_reason = @reason WHERE student_id = @studentId AND course_id = @courseId";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@status", (int)EnrollmentStatus.Rejected);
        AddParameter(command, "@reason", reason);
        command.ExecuteNonQuery();
    }
    
    public List<Course> GetPendingEnrollments(long teacherId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE c.teacher_id = @teacherId AND ce.status = @pendingStatus AND c.start_date > CURRENT_DATE";
        AddParameter(command, "@teacherId", teacherId);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);
        var courses = new List<Course>();
        using IDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(CourseDbRepository.MapDbRowToCourse(reader));
        }
        return courses;
    }
    
    private Course? GetById(long courseId)
    {
        var courseRepo = new CourseDbRepository();
        return courseRepo.GetById(courseId);
    }
    
    public List<Course> GetCompletedCourses(long studentId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT c.* FROM courses c JOIN course_enrollments ce ON c.id = ce.course_id WHERE ce.student_id = @studentId AND ce.status  IN (@acceptedStatus, @completedStatus) AND c.status = @finishedStatus ORDER BY c.start_date DESC";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)EnrollmentStatus.Completed);
        AddParameter(command, "@finishedStatus", (int)CourseStatus.Finished);
        var courses = new List<Course>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            courses.Add(CourseDbRepository.MapDbRowToCourse(reader));
        }
        return courses;
    }

    public List<long> GetCourseEnrollmentIds(long courseId)
    {
        List<long> studentIds = new();
        
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText =
            "SELECT DISTINCT student_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " +
            "WHERE ce.course_id = @courseId AND (ce.status = @acceptedStatus OR ce.status = @pendingStatus);";

        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);
        
        using IDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            studentIds.Add(reader.GetInt64(0));
        }

        return studentIds;
    }

    public List<Student?> GetCourseEnrollmentStudents(long courseId)
    {
        List<long> studentIds = GetCourseEnrollmentIds(courseId);
        return GetStudentsFromIds(studentIds);
    }

    private List<Student?> GetStudentsFromIds(List<long> studentIds)
    {
        List<Student?> students = new();

        StudentDbRepository studentRepository = new StudentDbRepository();
        
        foreach (long id in studentIds)
        {
            students.Add(studentRepository.GetById(id));
        }

        return students;
    }
    
    private List<Course?> GetCoursesFromIds(List<long> courseIds)
    {
        List<Course?> courses = new();

        CourseDbRepository courseRepository = new CourseDbRepository();
        
        foreach (long id in courseIds)
        {
            courses.Add(courseRepository.GetById(id));
        }

        return courses;
    }

    public List<long> GetStudentCoursesIds(long studentId)
    {
        List<long> courseIds = new();
        
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText =
            "SELECT DISTINCT course_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " +
            "WHERE ce.student_id = @studentId AND (ce.status = @acceptedStatus OR ce.status = @completedStatus OR ce.status = @pendingStatus);";

        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)EnrollmentStatus.Completed);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);
        
        using IDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            courseIds.Add(reader.GetInt64(0));
        }

        return courseIds;
    }

    public List<Course?> GetStudentCourses(long studentId)
    {
        List<long> studentIds = GetStudentCoursesIds(studentId);
        return GetCoursesFromIds(studentIds);
    }

    public void RejectStudentCourseEnrollment(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @canceledStatus WHERE student_id = @studentId";
        AddParameter(command, "@canceledStatus", (int)EnrollmentStatus.Rejected);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    
    public void AcceptStudentCourseEnrollment(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @acceptedStatus WHERE student_id = @studentId";
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    
    public List<CourseEnrollment> AutoAcceptPendingEnrollments()
    {
        List<CourseEnrollment> results = GetToBeAcceptedEnrollments();
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"
        UPDATE course_enrollments ce
        SET status = @acceptedStatus
        FROM courses c
        WHERE ce.course_id = c.id
            AND ce.status = @pendingStatus
            AND ce.is_deleted = false
            AND c.start_date <= CURRENT_DATE + INTERVAL '7 days'
            AND c.start_date > CURRENT_DATE;
        ";

        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);

        command.ExecuteNonQuery();
        return results;
    }
    
    private List<CourseEnrollment> GetToBeAcceptedEnrollments()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"
        SELECT student_id, course_id
        FROM course_enrollments ce JOIN courses c ON ce.course_id = c.id
        WHERE ce.course_id = c.id
            AND ce.status = @pendingStatus
            AND ce.is_deleted = false
            AND c.start_date <= CURRENT_DATE + INTERVAL '7 days'
            AND c.start_date > CURRENT_DATE;
        ";

        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)EnrollmentStatus.Pending);

        using IDataReader reader = command.ExecuteReader();

        List<CourseEnrollment> result = new();

        while (reader.Read())
        {
            result.Add(new CourseEnrollment
            {
                StudentId = Convert.ToInt64(reader["student_id"]),
                CourseId = Convert.ToInt64(reader["course_id"]),
                Status = EnrollmentStatus.Pending
            });
        }

        return result;
    }
}
