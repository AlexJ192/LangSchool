using QuestPDF.Fluent;
using QuestPDF.Helpers;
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
        .GeneratePdf(); 
    }

    private void RenderStudentContent(IContainer content, StudentReportDto data)
    {
        content.Column(column =>
        {
            column.Spacing(10);
            
            column.Item().Text("Pregled svih učenika u sistemu")
                .FontSize(12)
                .FontColor(ReportTheme.DarkTextColor);
            
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1);  
                    columns.RelativeColumn(2);  
                    columns.RelativeColumn(2);  
                    columns.RelativeColumn(3);  
                    columns.RelativeColumn(2);  
                });
                
                table.Header(header =>
                {
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("ID").Bold();
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Ime").Bold();
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Prezime").Bold();
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Email").Bold();
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Broj telefona").Bold();
                  
                });
                column.Item().LineHorizontal(1.5f).LineColor(ReportTheme.PrimaryColor);
                column.Item().PaddingTop(2); 
                
                column.Item().Table(dataTable =>
                {
                    dataTable.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                    });
                    int rowIndex = 0;
                    foreach (var student in data.Students)
                    {
                        bool isEvenRow = rowIndex++ % 2 == 0;
                        dataTable.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(student.Id);
                        dataTable.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(student.FirstName);
                        dataTable.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(student.LastName);
                        dataTable.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(student.Email);
                        dataTable.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(student.PhoneNumber);
                    }
                });
            });
           
        });
    }
}
