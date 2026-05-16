using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LangSchool.Uix.Views;

namespace LangSchool.Uix;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // FIXME: Delete before merge
            // desktop.MainWindow = new LogInForm();
            desktop.MainWindow = new TeacherHomeWindow(10);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
