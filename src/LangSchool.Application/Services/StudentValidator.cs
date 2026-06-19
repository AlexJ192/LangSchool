using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class StudentValidator: UserService, IStudentValidationRule
{
    private readonly IEnumerable<IStudentValidationRule> _rules;
    public StudentValidator(IEnumerable<IStudentValidationRule> rules)
    {
        _rules = rules;
    }

    public void Validate(Student student)
    {
        foreach (var rule in _rules)
        {
            rule.Validate(student);
        }
    }
    
}