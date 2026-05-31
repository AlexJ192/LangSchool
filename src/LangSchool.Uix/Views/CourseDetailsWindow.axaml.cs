using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseDetailsWindow : Window
{
    private readonly CourseDetailsViewModel _viewModel;
    public CourseDetailsWindow(CourseDetailsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        this.Opened += OnWindowOpened;
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
         _viewModel.LoadStudents();
        LanguageBlock.Text = _viewModel.Course.Language;
        LanguageLevelBlock.Text = _viewModel.Course.LanguageLevel.ToString();
        StartDateBlock.Text = _viewModel.Course.StartDate.ToString();
        DurationBlock.Text = _viewModel.Course.DurationInWeeks.ToString();
        WayOfTeachingBlock.Text = _viewModel.Course.IsOnline ? "Online" : "Uzivo";
        AceptEnrollmentButton.IsVisible =_viewModel.CanBeUpdated;
        RejectEnrollmentButton.IsVisible = _viewModel.CanBeUpdated;
        AceptEnrollmentButton.IsEnabled = !_viewModel.CanBeUpdated;
        RejectEnrollmentButton.IsEnabled = !_viewModel.CanBeUpdated;
        PenalizeButton.IsVisible = _viewModel.CanPenalize;
    }
    /*private void LoadStudents()
    {
        try
        {
            var allStudents = _enrollmentService.GetCourseEnrolledStudents(_course.Id);
            IEnumerable<StudentViewModel> students = Enumerable.Empty<StudentViewModel>();
            foreach (var student in allStudents)
            {
                var enrollment = _enrollmentService.GetEnrollment(student.Id, _course.Id);
                if (enrollment.Status == CourseEnrollmentStatus.Deleted ||
                    enrollment.Status == CourseEnrollmentStatus.Withdrawn) continue;
                students = students.Append(new StudentViewModel(student, enrollment));
            }
            StudentsDataGrid.ItemsSource = students;
            ClearSelection();
        }
        catch (Exception e)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju studenata: {e.Message}");
            Exception? current = e;
            int level = 0;
            while (current != null)
            {
                Console.WriteLine("==============");
                Console.WriteLine($"LEVEL: {level}");
                Console.WriteLine($"TYPE: {current.GetType().FullName}");
                Console.WriteLine($"MESSAGE: {current.Message}");
                Console.WriteLine("STACK TRACE:");
                Console.WriteLine(current.StackTrace);
                current = current.InnerException;
                level++;
            }
        }
    }*/
    private async void PenalizeButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedStudent == null) return;
        var result = await InputDialog.ShowAsync(this, "Dodavanje penalnog boda", "Razlog");
        if (!string.IsNullOrWhiteSpace(result))  _viewModel.PenalizeStudent(_viewModel.SelectedStudent.StudentId, result);
    }
    private async void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedStudent == null) return;
        var result = await InputDialog.ShowAsync(this, "Odbijanje prijave", "Razlog odbijanja");
        if (!string.IsNullOrWhiteSpace(result))  _viewModel.RejectStudent(_viewModel.SelectedStudent.StudentId, result);
        
    }
    private async void AceptEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedStudent == null) return;
        if (await ConformationDialog.ShowAsync(this, "Prihvatanje prijave", "Da li ste sigurni da zelite da prihvatite prijavu?"))  _viewModel.AcceptStudent(_viewModel.SelectedStudent.StudentId);
        //LoadStudents();
    }
    private void HandleStudentSelection(object? sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedStudent = StudentsDataGrid.SelectedItem as  CourseEnrollmentViewModel;
        AceptEnrollmentButton.IsEnabled = true;
        RejectEnrollmentButton.IsEnabled = true;
        PenalizeButton.IsEnabled = true;
    }
    private void ClearSelection()
    {
        StudentsDataGrid.SelectedItem = null;
        AceptEnrollmentButton.IsEnabled = false;
        RejectEnrollmentButton.IsEnabled = false;
        PenalizeButton.IsEnabled = false;
    }
}