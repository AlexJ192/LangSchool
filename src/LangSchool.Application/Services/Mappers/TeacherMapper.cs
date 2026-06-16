using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.Mappers;

public static class TeacherMapper {
    public static Teacher MapToTeacher(TeacherInputDto dto)
    {
        if (dto.Id > 0)
        {
            return new Teacher(
                dto.Id,
                dto.Name,
                dto.Surname,
                dto.Gender,
                dto.DateOfBirth,
                dto.PhoneNumber,
                dto.EmailAddress,
                dto.Password,
                dto.Language,
                dto.LanguageLevel,
                dto.DateAdded
            );
        }
        else
        {
            return new Teacher(
                dto.Name,
                dto.Surname,
                dto.Gender,
                dto.DateOfBirth,
                dto.PhoneNumber,
                dto.EmailAddress,
                dto.Password,
                dto.Language,
                dto.LanguageLevel,
                dto.DateAdded
            );
        }
    }

    public static TeacherInputDto MapToDto(Teacher teacher)
    {
        return new TeacherInputDto
        {
            Id = teacher.Id,
            Name = teacher.Name,
            Surname = teacher.Surname,
            Gender = teacher.Gender,
            DateOfBirth = teacher.DateOfBirth,
            PhoneNumber = teacher.PhoneNumber,
            EmailAddress = teacher.EmailAddress,
            Password = teacher.Password,
            Language = teacher.Language,
            LanguageLevel = teacher.LanguageLevel,
            DateAdded = teacher.DateAdded
        };
    }
}
