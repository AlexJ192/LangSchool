using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseClosingWindow : Window
{
    private readonly CourseOverviewViewModel _viewModel;
    private readonly long _userId;
    public CourseClosingWindow(long userId, ICourseService courseService,ITeacherService teacherService,ICourseEnrollmentRepository enrollmentRepository,bool isStudent = false)
    {
        InitializeComponent();
        _viewModel = new CourseOverviewViewModel(courseService, teacherService,enrollmentRepository, userId, isStudent);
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
        var courseClosingForm = new GradingStudentsWindow(_viewModel.SelectedCourse, _userId);
        courseClosingForm.Show();
    }
}
