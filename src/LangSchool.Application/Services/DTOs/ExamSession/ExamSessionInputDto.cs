using LangSchool.Application.Domain;

namespace LangSchool.Application.Services.DTOs.ExamSession;

public class ExamSessionInputDto
{
    public long Id { get; set; }
    public long TeacherId { get; set; }
    public string Language { get; set; } = string.Empty;
    public LanguageLevel LanguageLevel { get; set; }
    public DateTime ExamDateTime { get; set; }
    public int MaxStudents { get; set; }
    public ExamSessionStatus Status { get; set; } = ExamSessionStatus.Scheduled;
}
