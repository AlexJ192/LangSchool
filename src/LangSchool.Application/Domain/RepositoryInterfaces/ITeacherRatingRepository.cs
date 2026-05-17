using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface ITeacherRatingRepository
{
    TeacherRating? GetStudentAndCourse(long studentId, long courseId);
    List<TeacherRating> GetByTeacher(long teacherId);
    List<TeacherRating> GetByStudent(long studentId);
    double GetAverageRatingForTeacher(long teacherId);
    void AddRating(TeacherRating rating);
    bool HasRated(long studentId, long courseId);
}