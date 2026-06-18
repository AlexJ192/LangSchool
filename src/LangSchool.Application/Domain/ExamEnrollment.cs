namespace LangSchool.Application.Domain;

public enum ExamEnrollmentStatus
{
    Pending = 0,
    Rejected = 1,
    Accepted = 2,
    Passed = 3,
    Failed = 4
}

public class ExamEnrollment
{
    public long StudentId { get; private set; }
    public long ExamId { get; private set; }
    public ExamEnrollmentStatus Status { get; private set; }
    public ExamEnrollmentGrade? Grade { get; private set; }

    public ExamEnrollment(
        long studentId,
        long examId,
        ExamEnrollmentStatus status = ExamEnrollmentStatus.Pending,
        ExamEnrollmentGrade? grade = null)
    {
        StudentId = studentId;
        ExamId = examId;
        Status = status;
        Grade = grade;
    }

    public void Accept()
    {
        Status = ExamEnrollmentStatus.Accepted;
    }

    public bool IsPending() => Status == ExamEnrollmentStatus.Pending;
    public bool HasFinished() => Status == ExamEnrollmentStatus.Passed || Status == ExamEnrollmentStatus.Failed;
    public bool HasPassed() => Status == ExamEnrollmentStatus.Passed;

    public void GradeExam(ExamEnrollmentGrade grade)
    {
        if (grade.StudentId != StudentId)
        {
            throw new InvalidOperationException("Ocena se može dodeliti samo odgovarajućem studentu.");
        }

        bool passed = grade.ReadingExamPoints >= ExamEnrollmentGrade.ReadingExamMaxPoints / 2 &&
                      grade.WritingExamPoints >= ExamEnrollmentGrade.WritingExamMaxPoints / 2 &&
                      grade.ListeningExamPoints >= ExamEnrollmentGrade.ListeningExamMaxPoints / 2 &&
                      grade.OralExamPoints >= ExamEnrollmentGrade.OralExamMaxPoints / 2 &&
                      grade.TotalPoints >= 160;

        Status = passed ? ExamEnrollmentStatus.Passed : ExamEnrollmentStatus.Failed;
    }
}
