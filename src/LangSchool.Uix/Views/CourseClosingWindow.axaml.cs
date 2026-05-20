using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseClosingWindow : Window
{
    private readonly CourseOverviewViewModel _viewModel;
    private readonly bool _isStudent;
    private readonly long _userId;
   

    public CourseClosingWindow(long userId, bool isStudent = false)
    {
        InitializeComponent();
        _isStudent = isStudent;
        _userId = userId;
        var courseService = new CourseService(new CourseDbRepository());
        var enrollmentRepository = new CourseEnrollmentDbRepository();
        _viewModel = new CourseOverviewViewModel(courseService, enrollmentRepository, userId, isStudent);
        DataContext = _viewModel;
        this.Opened += async (_, _) => await LoadCourses();

    }

    private async void OnWindowOpened(object? sender, EventArgs e)
    {
        await LoadCourses();
    }

    private async Task LoadCourses()
    {
        await _viewModel.LoadClosingCourses();
        ClearSelection();
    }

    private void ClearSelection()
    {
        CoursesDataGrid.SelectedItem = null;
        CloseCourseButton.IsEnabled = false;
    }

    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedCourse = CoursesDataGrid.SelectedItem as CourseViewModel;
        CloseCourseButton.IsEnabled = true;
    }

    private void CloseCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
}
