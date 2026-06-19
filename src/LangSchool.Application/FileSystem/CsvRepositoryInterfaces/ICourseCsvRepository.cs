using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface ICourseCsvRepository
{
    long Insert(Course course);
    int Update(Course course);
    int Delete(long courseId);
    int Cancel(long courseId);
    void ReplaceTeacher(long courseId, long teacherId);
    void UndoTeacher(long courseId);
    int UpdateClassroomCount(int classroomNumber);
    void FinishCourse(long courseId);
    void UpdateCoursesForDeletedTeacher(Teacher teacher);
    void SynchronizeWithDatabase(List<Course> courses);
}