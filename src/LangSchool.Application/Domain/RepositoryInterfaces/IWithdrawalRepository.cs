using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IWithdrawalRepository
{
    WithdrawalSurvey? GetStudentAndCourse(long studentId, long courseId);
    WithdrawalSurvey? GetById(long id);
    List<WithdrawalSurvey>GetPendingForTeacher(long teacherId);
    List<WithdrawalSurvey>GetByStudent(long studentId);
    void RequestWithdrawal(WithdrawalSurvey survey);
    void UpdateStatus(long id,WithdrawalStatus status, string? teacherComment=null);
    bool HasPendingRequest(long studentId, long courseId);
    bool HasActiveWithdrawal(long studentId, long courseId);
    List<WithdrawalSurvey> GetByCourse(long courseId);
}