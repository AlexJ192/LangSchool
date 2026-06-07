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
    
    public CourseClosingWindow(CourseOverviewViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;  
        DataContext = viewModel;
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
        if (_viewModel.SelectedCourse == null) return;
        var closingViewModel = new CourseClosingViewModel( _viewModel.SelectedCourse.Id, _viewModel.GetCourseQueryService(), _viewModel.GetCourseClosureService());
        var closingForm = new CourseClosingForm(closingViewModel);
        closingForm.Show();
    }
}
