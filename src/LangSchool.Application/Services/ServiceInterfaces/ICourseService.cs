using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface ICourseService
{
    public List<CourseDisplayDto> GetCoursesByTeacher(long teacherId);
    public List<CourseDisplayDto> GetAvailableCourses();
    public List<CourseDisplayDto> GetAllCourses(CourseFilterDto? filter = null);
    public CourseDisplayDto GetExistingCourse(long courseId);
    public CourseDisplayDto? GetCourseById(long id);

    public CourseDisplayDto CreateCourse(CourseInputDto dto);
    public CourseDisplayDto UpdateCourse(CourseInputDto dto);
    public int DeleteCourse(long courseId);
    public int CancelCourse(long courseId);
    
    public int GetClassroomCount();
    public int UpdateClassroomCount(int classroomNumber);
    public void ReplaceTeacher(long courseId, long newTeacherId);
    public void UndoTeacher(long courseId);
    public void RequestCourseEnrollment(long studentId, long courseId);
    public void CancelEnrollmentRequest(long studentId, long courseId);
    public void AcceptStudentToCourse(long teacherId, long studentId, long courseId);
    public void RejectStudentFromCourse(long teacherId, long studentId, long courseId, string reason);
    public List<CourseDisplayDto> GetClosingCourses(long userId);
    public void FinishCourse(long courseId);
    public long RescheduleFinishedCourse(CourseDisplayDto dto);
    

}