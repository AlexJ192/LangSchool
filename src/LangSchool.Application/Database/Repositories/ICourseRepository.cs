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
    List<Course> GetAvailableCourses();
    int GetTotalClassroomCount();
    bool HasScheduleConflict(long teacherId, DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0);
    int CountOverlappingInPersonCourses(DateOnly startDate, DateOnly endDate, ClassDays days, long excludeCourseId = 0);
    void ReplaceTeacher(long courseId, long teacherId);
    int UpdateClassroomCount(int classroomNumber);
}