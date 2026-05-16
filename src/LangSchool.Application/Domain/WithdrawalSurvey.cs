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
    
}