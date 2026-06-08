using LangSchool.Application.Services.DTOs.Pdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

public class CourseQualityPdfBuilder
{
    public byte[] Build(CourseQualityReportDto data)
    {
        return Document.Create(container =>
        {
            container.ApplyReportLayout(
                reportTitle: "IZVEŠTAJ O KVALITETU KURSEVA",
                generationDate: data.GenerationDate,
                contentAction: content => RenderContent(content, data)
            );
        }).GeneratePdf();
    }
     private void RenderContent(IContainer content, CourseQualityReportDto data)
    {
        content.Column(column =>
        {
            column.Spacing(15);
            column.Item().Text("Statistika")
                .FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Metrika");
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Prosjek");
                    header.Cell().Element(ReportTheme.TableHeaderCell).Text("Varijansa");
                });

                AddMetricRow(table, "Pokazano znanje", data.AverageKnowledgeGrade, data.KnowledgeVariance,false);
                AddMetricRow(table, "Aktivnost studenata", data.AverageActivityGrade, data.ActivityVariance,true);
                AddMetricRow(table, "Ocena predavača", data.AverageTeacherRating, data.TeacherRatingVariance,false);
            });
            
            column.Item().Text("Statistika u procentima")
                .FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);

            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c =>
                {
                    c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                    {
                        col.Item().Text("Uspešno završili kurs")
                            .FontSize(11).FontColor(ReportTheme.DarkTextColor);
                        col.Item().Text($"{data.CompletionRate:F1}%")
                            .FontSize(24).Bold().FontColor(ReportTheme.SecondaryColor);
                    });
                });
                
                row.RelativeItem().Element(c =>
                {
                    c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                    {
                        col.Item().Text("Odustali od kursa")
                            .FontSize(11).FontColor(ReportTheme.DarkTextColor);
                        col.Item().Text($"{data.DropoutRate:F1}%")
                            .FontSize(24).Bold().FontColor(ReportTheme.AccentColor);
                    });
                });
            });

            if (data.CourseDetails.Any())
            {
                column.Item().Text("Detalji po kursevima")
                    .FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);

                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Kurs");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Znanje");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Aktivnost");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Ocjena predavača");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Završili");
                    });

                    int rowIndex = 0;
                    foreach (var detail in data.CourseDetails)
                    {
                        bool isEvenRow = rowIndex++ % 2 == 0;
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{detail.Language} {detail.LanguageLevel}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{detail.AverageKnowledgeGrade:F2}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{detail.AverageActivityGrade:F2}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{detail.AverageTeacherRating:F2}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(detail.CompletedCount.ToString());
                    }
                });
            }
            
            column.Item().PaddingTop(10).Element(c =>
            {
                c.Background(Colors.Grey.Lighten4)
                    .Padding(8)
                    .Text("(Napomena: Varijansa pokazuje koliko se ocene razlikuju. "
                        + "Niska varijansa (0-1) znači da su svi studenti dobili slične ocene. "
                        + "Visoka varijansa (>2) znači da su ocene raspršene.)")
                    .FontSize(8)
                    .FontColor(ReportTheme.MutedTextColor);
            });
        });
    }
    private static void AddMetricRow(TableDescriptor table, string metric, double average, double variance, bool isEvenRow)
    {
        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(metric);
        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{average:F2}");
        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{variance:F2}");
    }
}