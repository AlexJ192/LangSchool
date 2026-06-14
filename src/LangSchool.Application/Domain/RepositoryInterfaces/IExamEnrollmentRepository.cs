using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamEnrollmentRepository
{
    List<ExamEnrollment> GetExamEnrollments(long examId);
    List<Student> GetStudentsEnrolledInExam(long examId);
    bool IsStudentEnrolledInExam(long studentId, long examId);
    bool HasStudentPassedLanguageLevel(long studentId, string language, LanguageLevel level);
    int GetEnrolledCountForExam(long examId);
    List<ExamSession> GetAvailableExamsByLanguageAndLevel(string language, string level);
    void EnrollStudentToExam(long studentId, long examId);
    bool IsExamFull(long examId);
    bool CanCancelExamEnrollment(long studentId, long examId);
    void CancelExamEnrollment(long studentId, long examId);
    List<ExamEnrollment> GetExamEnrollmentsForStudent(long studentId);
    bool HasStudentPassedExam(long studentId, string language, LanguageLevel level);
    bool HasStudentFailedThisExam(long studentId, long examId);
    int GetGradeForExam(long studentId, long examId);
    void DeleteStudentExamEnrollments(long studentId);
    void UpdateExamEnrollment(ExamEnrollment enrollment);
    List<ExamEnrollment> GetExamEnrollmentsForExams(List<long> examIds);
}
