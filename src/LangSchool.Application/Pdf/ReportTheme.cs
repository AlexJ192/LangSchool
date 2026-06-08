using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LangSchool.Application.Pdf;

public static class ReportTheme
{
    
    public static string PrimaryColor => "#06402B";    
    public static string SecondaryColor => "#8E44AD";  
    public static string AccentColor => "#FBBB62";
    public static string HeaderBackground => "#DDE3E9";   
    public static string BorderColor => "#DDE3E9";        
    public static string DarkTextColor => "#2C3E50";      
    public static string MutedTextColor => "#7F8C8D";
    public static string TableRowEven => "#F5F5F5";       
    public static string TableRowOdd => "#FFFFFF";  

    
    public static TextStyle ReportTitleStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(20).Bold().FontColor(PrimaryColor);

    public static TextStyle SectionHeaderStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(14).Bold().FontColor(SecondaryColor);

    public static TextStyle SubHeaderStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(12).Bold().FontColor(DarkTextColor);
    
    public static TextStyle StandardTextStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(10).FontColor(DarkTextColor);
    public static TextStyle MetricValueStyle(this TextStyle style)
        => style.FontFamily(Fonts.Arial).FontSize(11).Bold().FontColor(AccentColor);
    
    
    public static IContainer TableHeaderCell(this IContainer container)
        => container.Background(HeaderBackground).Padding(8).AlignCenter().AlignMiddle();
    public static IContainer TableHeaderRow(this IContainer container)
        => container.BorderBottom(2).BorderColor(PrimaryColor);

    public static IContainer TableCell(this IContainer container,bool isEvenRow = false)
        => container.Background(isEvenRow  ? TableRowEven  : TableRowOdd)
                    .Padding(6)
                    .BorderBottom(0.5f)
                    .BorderColor(BorderColor).AlignCenter().AlignMiddle();
    public static IContainer MetricCard(this IContainer container)
        => container.Background(Colors.Grey.Lighten4)
            .Padding(12)
            .Border(1)
            .BorderColor(PrimaryColor);

    public static IContainer HighlightsCard(this IContainer container)
        => container.Background(AccentColor)
            .Padding(12)
            .Border(0.5f);
}
