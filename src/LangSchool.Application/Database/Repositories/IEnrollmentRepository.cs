using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IEnrollmentRepository
{
    bool IsStudentEnrolledInCourse(long studentId, long courseId);
    bool IsStudentEnrolledInExam(long studentId, long courseId);
}