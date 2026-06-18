namespace LangSchool.Application.Services.DTOs.Pdf;

public class StudentReportDto
{
    public string Title { get; set; } = "Izveštaj o učenicima";
    public DateTime GenerationDate { get; set; } = DateTime.Now;
    public List<StudentDetailsDto> Students { get; set; } = new();
    
}