using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.ServiceInterfaces;

public interface IExamEnrollmentService
{
    public bool IsStudentEnrolledInExam(long studentId, long examId);
    bool HasStudentPassedLanguageLevel(long studentId, string language, LanguageLevel level);
    int GetEnrolledCountForExam(long examId);
    void EnrollStudentToExam(long studentId, long examId);
    List<ExamSession> GetAvailableExamsForStudent(long studentId);
    void CancelExamEnrollment(long studentId, long examId);
    bool CanCancelExamEnrollment(long studentId, long examId);
    bool HasStudentPassedExam(long studentId, string language, LanguageLevel level);
    bool HasStudentFailedThisExam(long studentId, long examId);
    List<ExamEnrollment> GetExamEnrollmentsForStudent(long studentId);
    ExamSession GetExamById(long examId);
    int GetGradeForExam(long studentId, long examId);
    Dictionary<ExamSession, List<ExamEnrollment>> GetEnrollmentsForExamsInNextFiveDays(long? teacherId = null);
    void ConfirmExam(long examId);
    void GradeExam(long examId, IReadOnlyCollection<ExamEnrollmentGrade> grades);
}