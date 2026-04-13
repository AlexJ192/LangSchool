using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class CourseOverviewWindow : Window
{
    private readonly long _teacherId;
    private readonly CourseService _courseService;
    private CourseViewModel? _selectedCourse;

    public CourseOverviewWindow(long teacherId)
    {
        _teacherId = teacherId;
        _courseService = new CourseService(new CourseDbRepository());
        InitializeComponent();
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        LoadCourses();
    }
    private void LoadCourses()
    {
        try
        {
            var allCourses = _courseService.FindCourseByTeacher(_teacherId);
            CoursesDataGrid.ItemsSource = allCourses.Select(c => new CourseViewModel(c)).ToList();
            ClearSelection();
        }
        catch(Exception exception)
        {
            ErrorDialog.ShowError(this,$"Greška pri učitavanju kurseva: {exception.Message}");
        }
        
    }

    private void ClearSelection()
    {
        CoursesDataGrid.SelectedItem = null;
        UpdateCourseButton.IsEnabled = false;
        CancelCourseButton.IsEnabled = false;
        DeleteCourseButton.IsEnabled = false;
    }

    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e)
    {
        _selectedCourse=CoursesDataGrid.SelectedItem as CourseViewModel;
        bool canUpdate = _selectedCourse?.CanBeUpdated ?? false;
        UpdateCourseButton.IsEnabled = canUpdate;
        CancelCourseButton.IsEnabled = canUpdate;
        DeleteCourseButton.IsEnabled=_selectedCourse!=null;
    }

    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog=new CourseFormWindow(_teacherId,existingCourse:null);
        await dialog.ShowDialog(this);
        LoadCourses();
    }

    private async void UpdateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedCourse == null) return;
        var course=_courseService.FindCourseById(_selectedCourse.Id);
        if (course == null) return;
        var dialog=new CourseFormWindow(_teacherId,existingCourse:course);
        await dialog.ShowDialog(this);
        LoadCourses();
    }

    private async void CancelCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if(_selectedCourse==null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda otkazivanja", message: $"Da li ste sigurni da želite da otkažeze kurs '{_selectedCourse.Language} {_selectedCourse.LanguageLevel}' ?");
        if(!confirmed) return;
        try {
            _courseService.CancelCourse(_selectedCourse.Id);
            LoadCourses();
        }
        catch (CourseService.CourseValidationException exception) {
            ErrorDialog.ShowError(this,exception.Message);
        }
        
    }

    private async void DeleteCourseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda brisanja", message: $"Da li ste sigurni da želite da obrišete kurs '{_selectedCourse.Language} {_selectedCourse.LanguageLevel}' ?");
        if(!confirmed) return;
        try
        {
            _courseService.DeleteCourse(_selectedCourse.Id);
            LoadCourses();
        }
        catch (CourseService.CourseValidationException exception)
        {
            ErrorDialog.ShowError(this,exception.Message);
        }
    }
}