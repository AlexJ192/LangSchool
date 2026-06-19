using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using LangSchool.Application.Services;

namespace LangSchool.Application.Pdf;

public class ExamSuccessReportPdfBuilder : IPdfBuilder<ExamSuccessReportDto>
{
    public byte[] Build(ExamSuccessReportDto data) =>
        Document.Create(container =>
        {
            container.ApplyReportLayout(
                reportTitle: "IZVEŠTAJ O USPEŠNOSTI NA ISPITIMA",
                generationDate: DateTime.Now,
                contentAction: content => RenderContent(content, data)
            );
        }).GeneratePdf();

    private void RenderContent(IContainer content, ExamSuccessReportDto data)
    {
        content.Column(column =>
        {
            column.Spacing(15);
            if (data.Details.Any())
            {
                RenderLanguageDetailsSection(column, data.Details);
            }
            if (data.PassRatesByLevel.Any())
            {
                RenderLevelPassRatesSection(column, data.PassRatesByLevel);
            }
            RenderSummarySection(column, data);
            if (data.FinalScoreDistribution.Any())
            {
                RenderScoreDistributionSection(column, data.FinalScoreDistribution);
            }
        });
    }

    private void RenderSummarySection(ColumnDescriptor column, ExamSuccessReportDto data)
    {
        column.Item().Text("Pregled uspešnosti").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
        column.Item().Row(row =>
        {
            row.RelativeItem().Element(c =>
            {
                c.Border(1).BorderColor(ReportTheme.BorderColor).Padding(12).Column(col =>
                {
                    col.Item().Text("Najteži jezik na ispitima").FontSize(11).FontColor(ReportTheme.DarkTextColor);
                    col.Item().Text(data.HardestCourseLanguage).FontSize(20).Bold().FontColor(ReportTheme.AccentColor);
                });
            });
        });
    }

    private void RenderLanguageDetailsSection(ColumnDescriptor column, List<ExamSuccessPerLanguageDto> details)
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
                columns.RelativeColumn(1);
                columns.RelativeColumn(1.2f);
            });

            table.Header(header =>
            {
                var headers = new[] { "Jezik", "Izašlo", "Prolaz.", "Čitanje", "Pisanje", "Slušanje", "Usmeni", "Ukupno Bod." };

                foreach (var title in headers)
                {
                    header.Cell()
                          .Element(ReportTheme.TableHeaderCell)
                          .Text(title)
                          .FontSize(10)
                          .Bold();
                }
            });

            int rowIndex = 0;
            foreach (var langDetail in details)
            {
                bool isEvenRow = rowIndex++ % 2 == 0;

                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(langDetail.ExamLanguage);
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(langDetail.TotalStudents.ToString());
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.PassRatePercentage:F1}%");
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.AverageReadingPoints:F1}");
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.AverageWritingPoints:F1}");
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.AverageListeningPoints:F1}");
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.AverageOralPoints:F1}");
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{langDetail.AverageTotalPoints:F1}").Bold();
            }
        });
    }

    private void RenderLevelPassRatesSection(ColumnDescriptor column, List<LevelPassRateDto> passRates)
    {
        column.Item().Text("Prolaznost po nivoima").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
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
                header.Cell().Element(ReportTheme.TableHeaderCell).Text("Jezik");
                header.Cell().Element(ReportTheme.TableHeaderCell).Text("Nivo");
                header.Cell().Element(ReportTheme.TableHeaderCell).Text("Procenat Prolaznosti");
            });

            int rowIndex = 0;
            foreach (var rate in passRates)
            {
                bool isEvenRow = rowIndex++ % 2 == 0;

                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(rate.Language);
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(rate.Level).AlignCenter();
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text($"{rate.PassRatePercentage:F1}%").AlignRight();
            }
        });
    }

    private void RenderScoreDistributionSection(ColumnDescriptor column, List<ScoreDistributionDto> distribution)
    {
        column.Item().Text("Distribucija osvojenih bodova").FontSize(14).Bold().FontColor(ReportTheme.PrimaryColor);
        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(2);
                columns.RelativeColumn(1);
            });

            table.Header(header =>
            {
                header.Cell().Element(ReportTheme.TableHeaderCell).Text("Raspon bodova");
                header.Cell().Element(ReportTheme.TableHeaderCell).Text("Broj studenata");
            });

            int rowIndex = 0;
            foreach (var interval in distribution)
            {
                bool isEvenRow = rowIndex++ % 2 == 0;

                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(interval.Interval);
                table.Cell().Element(c => ReportTheme.TableCell(c, isEvenRow)).Text(interval.StudentCount.ToString()).AlignCenter();
            }
        });


        column.Item().PaddingTop(5).Element(c =>
        {
            c.Background(Colors.Grey.Lighten4).Padding(8).Text("(Napomena: Maksimalni broj bodova na ispitu iznosi 210. Granica za prolaz je ostvaren minimum od 50% bodova na svakom pojedinačnom modulu uz ukupno ostvarenih bar 160 bodova.)")
             .FontSize(8)
             .FontColor(ReportTheme.MutedTextColor);
        });
    }
}
