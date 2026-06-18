using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

public static class ReportLayoutExtensions
{
    public static void ApplyReportLayout(
        this IDocumentContainer container,
        string reportTitle,
        DateTime generationDate,
        Action<IContainer> contentAction)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.PageColor(Colors.White);

            page.Header().Column(headerCol =>
            {
                headerCol.Item().Row(row =>
                {
                    row.RelativeItem()
                        .Text(reportTitle)
                        .FontSize(18)
                        .Bold()
                        .FontColor(ReportTheme.PrimaryColor);
                    row.ConstantItem(160)
                        .AlignRight()
                        .Text($"Generisano: {generationDate:dd.MM.yyyy.} u {generationDate:HH:mm}")
                        .FontSize(9)
                        .FontColor(ReportTheme.SecondaryColor);
                });

                headerCol.Item()
                    .PaddingTop(5)
                    .LineHorizontal(2)
                    .LineColor(ReportTheme.PrimaryColor);
                
                headerCol.Item()
                    .PaddingTop(2)
                    .LineHorizontal(1)
                    .LineColor(ReportTheme.SecondaryColor);
            });

            page.Content().PaddingVertical(0.8f, Unit.Centimetre).Element(contentAction);

            page.Footer().Column(footerCol =>
            {
                footerCol.Item().LineHorizontal(0.5f).LineColor(ReportTheme.BorderColor);
                footerCol.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem()
                        .Text("LangSchool - Menadžment dokument")
                        .FontSize(8)
                        .Italic()
                        .FontColor(ReportTheme.MutedTextColor);
                    
                    row.RelativeItem()
                        .AlignRight()
                        .Text(x =>
                        {
                            x.Span("Stranica ").FontColor(ReportTheme.MutedTextColor);
                            x.CurrentPageNumber().FontColor(ReportTheme.PrimaryColor);
                            x.Span(" od ").FontColor(ReportTheme.MutedTextColor);
                            x.TotalPages().FontColor(ReportTheme.PrimaryColor);
                        });
                });
            });
        });
    }
}
