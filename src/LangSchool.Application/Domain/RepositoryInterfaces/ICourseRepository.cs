using LangSchool.Application.Domain;
namespace LangSchool.Application.Database.Repositories;

public interface ICourseRepository
{
    long Insert(Course course);
    int Update(Course course);
    int Delete(long courseId);
    int Cancel(long courseId);
    Course? GetById(long id);
    List<Course> GetByTeacherId(long teacherId);
    List<Course> GetAllCourses();
    int GetTotalClassroomCount();
    void ReplaceTeacher(long courseId, long teacherId);
    void UndoTeacher(long courseId);
    int UpdateClassroomCount(int classroomNumber);
    int GetEnrollmentCount(long courseId);
    void FinishCourse(long courseId);
}