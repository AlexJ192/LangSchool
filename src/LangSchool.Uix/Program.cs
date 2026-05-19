using Avalonia;
using LangSchool.Application.Services;

namespace LangSchool.Uix;

class Program
{
    [STAThread]

    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
