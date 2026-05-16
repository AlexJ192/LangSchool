using System.Data;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Application.Database.Repositories;

public class EnrollmentDbRepository:BaseRepository,IEnrollmentRepository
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

    public List<long> GetCourseEnrollmentIds(long courseId)
    {
        List<long> studentIds = new();
        
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText =
            "SELECT student_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " +
            "WHERE ce.course_id = @courseId AND ce.status == @acceptedStatus AND ce.status == @pendingStatus;";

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
            "SELECT course_id FROM students s LEFT OUTER JOIN course_enrollments ce ON s.id = ce.student_id " +
            "WHERE ce.student_id = @studentId AND ce.status == @acceptedStatus AND @ce.status == @completedStatus;";

        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@completedStatus", (int)EnrollmentStatus.Completed);
        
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
        command.CommandText = @"UPDATE course_enrollments SET status = @canceledStatus WHERE id = @studentId";
        AddParameter(command, "@canceledStatus", (int)EnrollmentStatus.Rejected);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
    
    public void AcceptStudentCourseEnrollment(long studentId)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = @"UPDATE course_enrollments SET status = @acceptedStatus WHERE id = @studentId";
        AddParameter(command, "@acceptedStatus", (int)EnrollmentStatus.Accepted);
        AddParameter(command, "@studentId", studentId);
        command.ExecuteNonQuery();
    }
}
