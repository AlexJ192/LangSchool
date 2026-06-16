using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.Teacher;

public class TeacherInputDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string LanguageLevel { get; set; } = string.Empty;
    public DateTime DateAdded { get; set; }
}
