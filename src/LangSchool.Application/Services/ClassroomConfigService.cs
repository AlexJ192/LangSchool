using LangSchool.Application.Database.Repositories;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class ClassroomConfigService:IClassroomConfigService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseCsvRepository _courseCsvRepository;

    public ClassroomConfigService(ICourseCsvRepository courseCsvRepository, ICourseRepository? courseRepository = null)
    {
        _courseRepository = courseRepository ?? new CourseDbRepository();
        _courseCsvRepository = courseCsvRepository;
    }
    public int GetClassroomCount()=> _courseRepository.GetTotalClassroomCount();
    public int UpdateClassroomCount(int classroomNumber) {
        if (classroomNumber <= 0) throw new CourseValidator.CourseValidationException("Broj učionica mora biti pozitivan broj.");
        _courseCsvRepository.UpdateClassroomCount(classroomNumber);
        return _courseRepository.UpdateClassroomCount(classroomNumber);
    }
}