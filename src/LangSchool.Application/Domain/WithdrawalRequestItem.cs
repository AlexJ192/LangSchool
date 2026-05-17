namespace LangSchool.Application.Domain;

public class WithdrawalRequestItem
{
    public long Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Expectations { get; set; } = string.Empty;
    public string MetExpectations { get; set; } = string.Empty;
    public string UnmetExpectations { get; set; } = string.Empty;
    public string WithdrawalReason { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public WithdrawalStatus Status { get; set; }
    public string? TeacherComment { get; set; }
    
    public bool IsPending => Status == WithdrawalStatus.Pending;
    public bool IsProcessed => Status == WithdrawalStatus.Approved || Status == WithdrawalStatus.Rejected;
    public string StatusText => Status switch
    {
        WithdrawalStatus.Pending => "Čeka odobrenje",
        WithdrawalStatus.Approved => "Odobreno",
        WithdrawalStatus.Rejected => "Odbijeno",
        WithdrawalStatus.Cancelled => "Poništeno",
        _ => "Nepoznato"
    };
    public string StatusColor => Status switch
    {
        WithdrawalStatus.Pending => "#E67E22",
        WithdrawalStatus.Approved => "#27AE60",
        WithdrawalStatus.Rejected => "#E74C3C",
        WithdrawalStatus.Cancelled => "#95A5A6",
        _ => "#7F8C8D"
    };
    
    public bool HasTeacherComment => !string.IsNullOrWhiteSpace(TeacherComment);
}