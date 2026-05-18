using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public interface IExamEnrollmentRepository
{
    bool IsStudentEnrolledInExam(long studentId, long examId);
    int GetEnrolledCountForExam(long examId);
    List<ExamSession> GetAvailableExamsByLanguageAndLevel(string language, string level);
    void EnrollStudentToExam(long studentId, long examId);
    bool IsExamFull(long examId);
}