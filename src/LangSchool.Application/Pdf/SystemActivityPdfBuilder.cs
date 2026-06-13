using System;
using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Pdf;

namespace LangSchool.Application.Pdf;

public class SystemActivityPdfBuilder
{
    public byte[] Build(SystemActivityReportDto data)
    {
        return Document.Create(container =>
        {
            container.ApplyReportLayout(
                reportTitle: "IZVEŠTAJ O AKTIVNOSTI SISTEMA",
                generationDate: data.GenerationDate,
                contentAction: content => RenderContent(content, data)
            );
        }).GeneratePdf();
    }

    private void RenderContent(IContainer content, SystemActivityReportDto data)
    {
        content.Column(column => {
            column.Spacing(15);
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c =>
                {
                    c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                    {
                        col.Item().Text("Period izveštaja").FontSize(11).FontColor(ReportTheme.DarkTextColor);
                        col.Item().Text($"{data.PeriodStartDate:dd.MM.yyyy} - {data.PeriodEndDate:dd.MM.yyyy}").FontSize(16).Bold().FontColor(ReportTheme.PrimaryColor);
                    });
                });
                row.RelativeItem().Element(c =>
                {
                    c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                    {
                        col.Item().Text("Ukupno jezika").FontSize(11).FontColor(ReportTheme.DarkTextColor);
                        col.Item().Text(data.LanguageStats.Count.ToString()).FontSize(24).Bold().FontColor(ReportTheme.SecondaryColor);
                    });
                });
            });

            if (data.LanguageStats.Any())
            {
                column.Item().Text("Statistika po jezicima").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Jezik");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Kursevi");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Ispiti");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Prosecni broj penala");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Prosecni broj bodova");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Studenti");
                    });

                    int rowIndex = 0;
                    foreach (var stat in data.LanguageStats)
                    {
                        bool isEvenRow = rowIndex++ % 2 == 0;
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(stat.Language);
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(stat.CourseCount.ToString());
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(stat.ExamCount.ToString());
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{stat.AveragePenaltyPoints:F2}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{stat.AverageEarnedPoints:F2}");
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(stat.UniqueStudentsCount.ToString());
                    }
                });
            }

            if (data.MonthlyStats.Any())
            {
                column.Item().Text("Broj kreiranih kurseva po mesecima").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Mesec");
                        header.Cell().Element(ReportTheme.TableHeaderCell).Text("Broj kurseva");
                    });

                    int rowIndex = 0;
                    foreach (var monthlyStat in data.MonthlyStats)
                    {
                        bool isEvenRow = rowIndex++ % 2 == 0;
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(monthlyStat.Month);
                        table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(monthlyStat.CourseCount.ToString());
                    }
                });
            }
            
            if (data.MostPopularLanguage != null)
            {
                column.Item().Text("Najpopularniji jezik").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c =>
                    {
                        c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                        {
                            col.Item().Text("Najpopularniji jezik").FontSize(11).FontColor(ReportTheme.DarkTextColor);
                            col.Item().Text(data.MostPopularLanguage.Language).FontSize(16).Bold().FontColor(ReportTheme.PrimaryColor);
                        });
                    });
                    row.RelativeItem().Element(c =>
                    {
                        c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                        {
                            col.Item().Text("Ukupno studenata").FontSize(11).FontColor(ReportTheme.DarkTextColor);
                            col.Item().Text(data.MostPopularLanguage.UniqueStudentsCount.ToString()).FontSize(24).Bold().FontColor(ReportTheme.SecondaryColor);
                        });
                    });
                });
            }
        });
    }
}