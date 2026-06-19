using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface ICourseEnrollmentCsvRepository
{
    public CourseEnrollment? GetById(long studentId, long courseId);
    public void Insert(CourseEnrollment enrollment);
    public int Update(CourseEnrollment enrollment);
    public int Delete(CourseEnrollment enrollment);
    public List<CourseEnrollment> GetAllCourseEnrollments();
    public void CancelCourseEnrollment(long studentId, long courseId);
    public void DeleteCourseEnrollments(long studentId, long courseId);
    public void AcceptCourseEnrollment(long studentId, long courseId);
    public void RejectCourseEnrollment(long studentId, long courseId);
    public void SynchronizeWithDatabase(List<CourseEnrollment> enrollments);
}