using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ClassroomConfigWindow : Window
{
    private readonly CourseService _courseService;

    public ClassroomConfigWindow()
    {
        _courseService = new CourseService(new CourseDbRepository());
        InitializeComponent();
        LoadCurrentClassroomCount();
    }

    private void LoadCurrentClassroomCount()
    {
        ClassroomCountInput.Value = _courseService.GetClassroomCount();
    }

    private void SaveClassroomCountButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            int newCount = (int)(ClassroomCountInput.Value ?? 1);
            _courseService.UpdateClassroomCount(newCount);
            UserViewModel.ShowStatusMessage(StatusMessage, "Broj učionica je uspešno ažuriran", isError: false);
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }
    private void Back_Click(object sender, RoutedEventArgs e) => Close();
}