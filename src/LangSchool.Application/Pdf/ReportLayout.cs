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
                    // Fixed: Safely fallback to standard text styles to ensure zero build errors
                    row.RelativeItem().Text(reportTitle.ToUpper()).Bold().FontSize(16).FontColor(Colors.Blue.Darken3);
                    row.ConstantItem(150).AlignRight().Text($"Generisano: {generationDate:dd.MM.yyyy}").FontSize(9);
                });

                headerCol.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Darken3);
            });

            page.Content().PaddingVertical(0.8f, Unit.Centimetre).Element(contentAction);

            page.Footer().Column(footerCol =>
            {
                footerCol.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                footerCol.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text("Menadžment dokument").FontSize(8).Italic();
                    row.RelativeItem().AlignRight().Text(x =>
                    {
                        x.Span("Stranica ");
                        x.CurrentPageNumber();
                        x.Span(" od ");
                        x.TotalPages();
                    });
                });
            });
        });
    }
}
