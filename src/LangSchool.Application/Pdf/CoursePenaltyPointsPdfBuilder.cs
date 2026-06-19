using LangSchool.Application.Services.DTOs.Pdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

public class PenaltyPointsPdfBuilder
{
    public byte[] Build(PenaltyPointsDto data) =>
        Document.Create(container =>
        {
            container.ApplyReportLayout(
                reportTitle: "IZVEŠTAJ O KAZNENIM POENIMA",
                generationDate: DateTime.Now,
                contentAction: content => RenderContent(content, data));
        }).GeneratePdf();

    private void RenderContent(IContainer content, PenaltyPointsDto data)
    {
        content.Column(column =>
        {
            column.Spacing(15);

            // Korelacije
            column.Item().Text("Koeficijenti korelacije")
                .FontSize(14)
                .Bold()
                .FontColor(ReportTheme.PrimaryColor);

            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c =>
                {
                    c.Border(1)
                        .BorderColor(ReportTheme.BorderColor)
                        .Padding(12)
                        .Column(col =>
                        {
                            col.Item().Text("Grupisani podaci")
                                .FontSize(11)
                                .FontColor(ReportTheme.DarkTextColor);

                            col.Item().Text($"{data.GroupedCorrelation:F4}")
                                .FontSize(24)
                                .Bold()
                                .FontColor(ReportTheme.SecondaryColor);
                        });
                });

                row.RelativeItem().Element(c =>
                {
                    c.Border(1)
                        .BorderColor(ReportTheme.BorderColor)
                        .Padding(12)
                        .Column(col =>
                        {
                            col.Item().Text("Podaci po kursevima")
                                .FontSize(11)
                                .FontColor(ReportTheme.DarkTextColor);

                            col.Item().Text($"{data.CourseCorrelation:F4}")
                                .FontSize(24)
                                .Bold()
                                .FontColor(ReportTheme.AccentColor);
                        });
                });
            });

            // Grupisani podaci
            if (data.GroupedPenaltyPoints.Any())
            {
                column.Item().Text("Grupisani kazneni poeni")
                    .FontSize(14)
                    .Bold()
                    .FontColor(ReportTheme.PrimaryColor);

                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Kazneni poeni");

                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Prosečna ocena");

                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Broj studenata");

                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Ocenjenih upisa");
                    });

                    int rowIndex = 0;

                    foreach (var item in data.GroupedPenaltyPoints)
                    {
                        bool even = rowIndex++ % 2 == 0;

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text(item.PenaltyPoints.ToString());

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text($"{item.AverageGrade:F2}");

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text(item.StudentCount.ToString());

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text(item.GradedEnrollments.ToString());
                    }
                });
            }

            // Podaci po kursevima
            if (data.PenaltyPointsData.Any())
            {
                column.Item().Text("Kazneni poeni po kursevima")
                    .FontSize(14)
                    .Bold()
                    .FontColor(ReportTheme.PrimaryColor);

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
                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Kurs");

                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Kazneni poeni");

                        header.Cell().Element(ReportTheme.TableHeaderCell)
                            .Text("Prosečna ocena");
                    });

                    int rowIndex = 0;

                    foreach (var item in data.PenaltyPointsData)
                    {
                        bool even = rowIndex++ % 2 == 0;

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text(item.Language);

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text(item.TotalPenaltyPoints.ToString());

                        table.Cell().Element(c => ReportTheme.TableCell(c, even))
                            .Text($"{item.AverageGrade:F2}");
                    }
                });
            }

            column.Item()
                .PaddingTop(10)
                .Element(c =>
                {
                    c.Background(Colors.Grey.Lighten4)
                        .Padding(8)
                        .Text(
                            "Koeficijent korelacije je u opsegu od -1 do 1.")
                        .FontSize(8)
                        .FontColor(ReportTheme.MutedTextColor);
                });
        });
    }
}