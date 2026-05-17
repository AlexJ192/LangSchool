namespace LangSchool.Application.Domain;

public class WithdrawalSurvey
{
    public long Id { get; private set; }
    public long StudentId { get; private set; }
    public long CourseId { get; private set; }
    public string Expectations { get; private set; } = string.Empty;     
    public string MetExpectations { get; private set; } = string.Empty;   
    public string UnmetExpectations { get; private set; } = string.Empty; 
    public string WithdrawalReason { get; private set; } = string.Empty;            
    public WithdrawalStatus Status { get; private set; }
    public DateTime RequestDate { get; private set; }
    public DateTime? ResponseDate { get;private set; }
    public string? TeacherComment { get; private set; }

    private WithdrawalSurvey(){}

    public static WithdrawalSurvey CreateNew(long studentId, long courseId, string expectations, string metExpectations,
        string unmetExpectations, string withdrawalReason)
    {
        return new WithdrawalSurvey
        {
            StudentId = studentId,
            CourseId = courseId,
            Expectations = expectations,
            MetExpectations = metExpectations,
            UnmetExpectations = unmetExpectations,
            WithdrawalReason = withdrawalReason,
            Status = WithdrawalStatus.Pending,
            RequestDate = DateTime.Now
        };
    }
    
    public static WithdrawalSurvey LoadFromDatabase(
        long id,
        long studentId,
        long courseId,
        string expectations,
        string metExpectations,
        string unmetExpectations,
        string withdrawalReason,
        WithdrawalStatus status,
        DateTime requestDate,
        DateTime? responseDate,
        string? teacherComment)
    {
        return new WithdrawalSurvey
        {
            Id = id,
            StudentId = studentId,
            CourseId = courseId,
            Expectations = expectations,
            MetExpectations = metExpectations,
            UnmetExpectations = unmetExpectations,
            WithdrawalReason = withdrawalReason,
            Status = status,
            RequestDate = requestDate,
            ResponseDate = responseDate,
            TeacherComment = teacherComment
        };
    }
    
    public void UpdateStatus(WithdrawalStatus newStatus, string? comment = null)
    {
        Status = newStatus;
        ResponseDate = DateTime.Now;
        TeacherComment = comment;
    }
}