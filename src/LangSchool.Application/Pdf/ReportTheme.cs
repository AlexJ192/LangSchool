using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

public static class ReportTheme
{
    // Theme Colors
    public static string PrimaryColor => Colors.Blue.Darken3;
    public static string SecondaryColor => Colors.Blue.Lighten5;
    public static string MutedTextColor => Colors.Grey.Medium;
    public static string DarkTextColor => Colors.Grey.Darken3;
    public static string BorderColor => Colors.Grey.Lighten2;

    // Typography styles
    public static TextStyle ReportTitleStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(20).Bold().FontColor(PrimaryColor);

    public static TextStyle SectionHeaderStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(13).Bold().FontColor(PrimaryColor);

    public static TextStyle StandardTextStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(10).FontColor(DarkTextColor);

    // Reusable Element Containers
    public static IContainer TableHeaderCell(this IContainer container)
        => container.Background(SecondaryColor).Padding(6).BorderBottom(1.5f).BorderColor(PrimaryColor);

    public static IContainer TableCell(this IContainer container, bool alternateBackground = false)
        => container.Background(alternateBackground ? Colors.Grey.Lighten5 : Colors.White)
                    .Padding(6)
                    .BorderBottom(0.5f)
                    .BorderColor(BorderColor);

    public static IContainer HighlightsCard(this IContainer container)
        => container.Background(Colors.Grey.Lighten4)
                    .Padding(12)
                    .Border(0.5f)
                    .BorderColor(Colors.Grey.Lighten2);
}
