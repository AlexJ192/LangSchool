using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class ClassroomConfigService:IClassroomConfigService
{
    private readonly ICourseRepository _courseRepository;

    public ClassroomConfigService(ICourseRepository? courseRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
    }
    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    public int UpdateClassroomCount(int classroomNumber) {
        if (classroomNumber <= 0) throw new CourseValidator.CourseValidationException("Broj učionica mora biti pozitivan broj.");
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }
}