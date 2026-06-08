using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Uix.Views;

using LangSchool.Application.Pdf;
using LangSchool.Application.Services.DTOs.Pdf;
using QuestPDF.Infrastructure;

namespace LangSchool.Uix;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var pdfBuilder = new PdfBuilder();
        var pdfBytes =
                pdfBuilder.BuildStudentReport(new StudentReportDto
                {
                    Title = "Izveštaj o učenicima",
                    GenerationDate = DateTime.Now,
                    Students = new List<StudentDetailsDto>
            {
        new StudentDetailsDto { Id = "1", FirstName = "Marko", LastName = "Marković", Email = "marko@example.com", PhoneNumber = "123-456-7890" },
        new StudentDetailsDto { Id = "2", FirstName = "Jelena", LastName = "Janković", Email = "janko@example.com", PhoneNumber = "098-765-4321" }
            }
                });
        File.WriteAllBytes("student_report.pdf", pdfBytes);

        var backgroundService = new BackgroundService();
        ReduceMonthlyPenaltyPointsIfNeeded();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LogInForm();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public void ReduceMonthlyPenaltyPointsIfNeeded()
    {
        var configRepository = new ConfigDbRepository();
        DateTime today = DateTime.Today;
        DateTime? lastRun = configRepository.GetLastPenaltyReductionDate();

        bool isFirstDayOfMonth = today.Day == 1;
        if (!isFirstDayOfMonth)
        {
            return;
        }

        bool alreadyRunThisMonth = lastRun.HasValue && lastRun.Value.Year == today.Year && lastRun.Value.Month == today.Month;
        if (alreadyRunThisMonth)
        {
            return;
        }

        var studentService = new StudentService();
        studentService.ReducePenaltyPointsMonthly();
        configRepository.UpdateLastPenaltyReductionDate(today);
    }
}
