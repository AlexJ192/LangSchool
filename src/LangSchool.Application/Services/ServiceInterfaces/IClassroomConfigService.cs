namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IClassroomConfigService
{
    public int GetClassroomCount();
    public int UpdateClassroomCount(int classroomNumber);
}