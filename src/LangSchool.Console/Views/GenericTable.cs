using System.Reflection;
namespace LangSchool.Console.Views;

public static class GenericTable<T>
{
    public static void Draw(IEnumerable<T> items, string title = "") {
        if (!string.IsNullOrWhiteSpace(title)) System.Console.WriteLine($"\n--- {title.ToUpper()} ---");
        var itemsList = items.ToList();
        var properties = ReflectionHelper.GetPropertiesForDisplay<T>();
        if (!properties.Any()) {
            System.Console.WriteLine("Tip nema javnih svojstava za prikaz.");
            return; }
        if (!itemsList.Any()) {
            System.Console.WriteLine("Nema podataka za prikaz.");
            return; }
        var columnWidths = CalculateColumnWidths(itemsList, properties);
        DrawHeader(properties, columnWidths);
        DrawSeparator(properties, columnWidths);
        DrawRows(itemsList, properties, columnWidths);
    }
    private static Dictionary<PropertyInfo, int> CalculateColumnWidths(List<T> items, IReadOnlyList<PropertyInfo> properties) {
        var widths = new Dictionary<PropertyInfo, int>();
        foreach (var prop in properties)
        {
            int headerWidth = prop.Name.Length;
            int maxDataWidth = items.Max(item => {
                var value = ReflectionHelper.GetPropertyValue(item, prop);
                return value?.Length ?? 0;
            });
            int width = Math.Max(headerWidth, maxDataWidth) + 4;
            widths[prop] = Math.Min(width, 50); 
        }
        return widths;
    }
    private static void DrawHeader(IReadOnlyList<PropertyInfo> properties, Dictionary<PropertyInfo, int> columnWidths) {
        foreach (var prop in properties) {
            int width = columnWidths[prop];
            string header = prop.Name;
            int padding = (width - header.Length) / 2;
            System.Console.Write(new string(' ', padding));
            System.Console.Write(header);
            System.Console.Write(new string(' ', width - header.Length - padding));
        }
        System.Console.WriteLine();
    }
    private static void DrawSeparator(IReadOnlyList<PropertyInfo> properties, Dictionary<PropertyInfo, int> columnWidths) {
        foreach (var prop in properties)
        {
            int width = columnWidths[prop];
            System.Console.Write(new string('-', width));
        }
        System.Console.WriteLine();
    }
    private static void DrawRows(List<T> items, IReadOnlyList<PropertyInfo> properties, Dictionary<PropertyInfo, int> columnWidths) {
        for (int i = 0; i < items.Count; i++) {
            var item = items[i];
            foreach (var prop in properties)
            {
                int width = columnWidths[prop];
                string value = ReflectionHelper.GetPropertyValue(item, prop);
                if (ReflectionHelper.IsNumericType(prop)) System.Console.Write(CenterString(value,width));
                else System.Console.Write(value.PadRight(width));
            }
            System.Console.WriteLine();
        }
    }
    private static string CenterString(string text, int width)
    {
        if (text.Length >= width) return text;
        int padding = (width - text.Length) / 2;
        return new string(' ', padding) + text + new string(' ', width - text.Length - padding);
    }
}