using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class ClassroomConfigService:IClassroomConfigService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseCsvRepository _courseCsvRepository;

    public ClassroomConfigService(ICourseRepository? courseRepository = null, ICourseCsvRepository? courseCsvRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _courseCsvRepository = courseCsvRepository ?? new CourseCsvRepository();
    }
    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    public int UpdateClassroomCount(int classroomNumber) {
        if (classroomNumber <= 0) throw new CourseValidator.CourseValidationException("Broj učionica mora biti pozitivan broj.");
        _courseCsvRepository.UpdateClassroomCount(classroomNumber);
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }
}