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

    public ExamEnrollment(long studentId, long examId, ExamEnrollmentStatus status = ExamEnrollmentStatus.Pending)
    {
        StudentId = studentId;
        ExamId = examId;
        Status = status;
    }

    public void Accept()
    {
        Status = ExamEnrollmentStatus.Accepted;
    }

    public bool IsPending() => Status == ExamEnrollmentStatus.Pending;
}
