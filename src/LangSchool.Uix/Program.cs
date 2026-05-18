using Avalonia;
using LangSchool.Application.Services;

namespace LangSchool.Uix;

class Program
{
    private static EnrollmentBackgroundService? _backgroundService;

    [STAThread]

    public static void Main(string[] args)
    {
        _backgroundService = new EnrollmentBackgroundService();
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    } 

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
