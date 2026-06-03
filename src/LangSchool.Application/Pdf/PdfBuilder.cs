using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

// Assume this DTO lives in your Application DTO folder
public class StudentReportDto
{
    public string Title { get; set; } = "Izveštaj o učenicima";
    public DateTime GenerationDate { get; set; } = DateTime.Now;
    public List<StudentDetailsDto> Students { get; set; } = new();
}

public class StudentDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

public class PdfBuilder
{
    // Fix: Pass data into the method; do not instantiate services inside layout definitions!
    public byte[] BuildStudentReport(StudentReportDto data)
    {
        return Document.Create(container =>
        {
            container.ApplyReportLayout(
                reportTitle: data.Title,
                generationDate: data.GenerationDate,
                contentAction: content => RenderStudentContent(content, data)
            );
        })
        .GeneratePdf(); // Fix: Called outside Document.Create block!
    }

    private void RenderStudentContent(IContainer content, StudentReportDto data)
    {
        content.Column(column =>
        {
            column.Spacing(10);

            // Table Header Grid
            column.Item().Row(row =>
            {
                row.RelativeItem(1).Text("ID").Bold();
                row.RelativeItem(2).Text("Ime").Bold();
                row.RelativeItem(2).Text("Prezime").Bold();
                row.RelativeItem(3).Text("Email").Bold();
                row.RelativeItem(2).Text("Broj telefona").Bold();
            });

            // Table Rows
            foreach (var student in data.Students)
            {
                column.Item().BorderBottom(0.5f).BorderColor(ReportTheme.BorderColor).PaddingVertical(4).Row(row =>
                {
                    row.RelativeItem(1).Text(student.Id);
                    row.RelativeItem(2).Text(student.FirstName);
                    row.RelativeItem(2).Text(student.LastName);
                    row.RelativeItem(3).Text(student.Email);
                    row.RelativeItem(2).Text(student.PhoneNumber);
                });
            }
        });
    }
}
