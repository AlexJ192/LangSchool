using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IStudentValidationRule
{
    void Validate(Student student);
}