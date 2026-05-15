using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseOverviewWindow : Window
{
    private readonly CourseOverviewViewModel _viewModel;
    private readonly bool _isStudent;
    private readonly long _teacherId;
    private readonly long _userId;
    private readonly CourseService _courseService;
    private CourseViewModel? _selectedCourse;

    public CourseOverviewWindow(long userId, bool isStudent = false)
    {
        InitializeComponent();
        _isStudent = isStudent;
        _userId = userId;
        var courseService = new CourseService(new CourseDbRepository());
        var enrollmentRepository = new EnrollmentDbRepository();
        _viewModel = new CourseOverviewViewModel(courseService, enrollmentRepository, userId, isStudent);
        DataContext = _viewModel;
        this.Opened += async (_, _) => await LoadCoursesAsync();

    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        LoadCoursesWraper();
    }

    private void LoadCoursesWraper(string? languageFilter = null, LanguageLevel? levelFilter = null,
        DateOnly? start = null, DateOnly? end = null, int? durationFilter = null, bool? isOnlineFilter = null)
    {
        if (_isStudent)
        {
            DisableButtons();
            LoadAvailableCourses(languageFilter, levelFilter, start, end, durationFilter, isOnlineFilter);
        }
        else
        {
            LoadCourses(languageFilter, levelFilter, start, end, durationFilter, isOnlineFilter);
        }
    }
    private void LoadAvailableCourses(string? languageFilter = null, LanguageLevel? levelFilter = null, DateOnly? start = null, DateOnly? end = null, int? durationFilter = null, bool? isOnlineFilter = null)
    {
        try
        {
            var courses = _courseService.GetAvailableCourses();
            var filtered = FilterCourses(courses, languageFilter, levelFilter, start, end, durationFilter, isOnlineFilter);
            CoursesDataGrid.ItemsSource = filtered.Select(c => new CourseViewModel(c)).ToList();
            ClearSelection();
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju kurseva: {exception.Message}");
        }

    }

    private async Task LoadCoursesAsync()
    {
        await _viewModel.LoadCourses();
        ClearSelection();
        if (_isStudent)
        {
            DisableButtons();
        }
    }
    private void LoadCourses(string? languageFilter = null, LanguageLevel? levelFilter = null, DateOnly? start = null, DateOnly? end = null, int? durationFilter = null, bool? isOnlineFilter = null)
    {
        try
        {
            var allCourses = _courseService.GetCoursesByTeacher(_teacherId);
            var filtered = FilterCourses(allCourses, languageFilter, levelFilter, start, end, durationFilter, isOnlineFilter);
            CoursesDataGrid.ItemsSource = filtered.Select(c => new CourseViewModel(c)).ToList();
            ClearSelection();
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, $"Greška pri učitavanju kurseva: {exception.Message}");
        }

    }

    private static List<Course> FilterCourses(IEnumerable<Course> courses, string? languageFilter,
        LanguageLevel? levelFilter, DateOnly? startDate, DateOnly? endDate, int? durationFilter, bool? isOnlineFilter)
    {
        var filteringResult = courses;
        if (!string.IsNullOrWhiteSpace(languageFilter))
            filteringResult = filteringResult.Where(c => c.Language.Contains(languageFilter, StringComparison.OrdinalIgnoreCase));

        if (levelFilter.HasValue)
            filteringResult = filteringResult.Where(c => c.LanguageLevel == levelFilter);
        if (startDate.HasValue)
            filteringResult = filteringResult.Where(c => c.StartDate >= startDate);
        if (endDate.HasValue)
            filteringResult = filteringResult.Where(c => c.StartDate <= endDate);
        if (durationFilter.HasValue && durationFilter > 0)
            filteringResult = filteringResult.Where(c => c.DurationInWeeks == durationFilter);
        if (isOnlineFilter.HasValue)
            filteringResult = filteringResult.Where(c => c.IsOnline == isOnlineFilter);
        return filteringResult.ToList();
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
        _viewModel.SelectedCourse = CoursesDataGrid.SelectedItem as CourseViewModel;
        bool canUpdate = _viewModel.SelectedCourse?.CanBeUpdated ?? false;
        UpdateCourseButton.IsEnabled = canUpdate;
        CancelCourseButton.IsEnabled = canUpdate;
        DeleteCourseButton.IsEnabled = _viewModel.SelectedCourse != null;
    }

    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new CourseFormWindow(_viewModel,_userId, existingCourse: null);
        await dialog.ShowDialog(this);
        await LoadCoursesAsync();
    }

    private async void UpdateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        var courseService = new CourseService(new CourseDbRepository());
        var course = courseService.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        var dialog = new CourseFormWindow(_viewModel,_userId, existingCourse: course);
        await dialog.ShowDialog(this);
        await LoadCoursesAsync();
    }

    private async void CancelCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda otkazivanja", message: $"Da li ste sigurni da želite da otkažeze kurs '{_viewModel.SelectedCourse.Language} {_viewModel.SelectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
       await _viewModel.CancelCourse(_viewModel.SelectedCourse.Id);

    }

    private async void DeleteCourseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda brisanja", message: $"Da li ste sigurni da želite da obrišete kurs '{_selectedCourse.Language} {_selectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
        try
        {
            _courseService.DeleteCourse(_selectedCourse.Id);
            LoadCourses();
        }
        catch (CourseValidator.CourseValidationException exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }

    private void SearchCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        string? language = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? null : LanguageFilterBox.Text.Trim();
        LanguageLevel? level = null;
        if (LevelFilterComboBox.SelectedItem is ComboBoxItem selectedLevel)
        {
            level = Enum.Parse<LanguageLevel>(selectedLevel.Content!.ToString()!);
        }

        DateOnly? startDate = StartDateFromPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateFromPicker.SelectedDate.Value.DateTime) : null;
        DateOnly? endDate = StartDateToPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateToPicker.SelectedDate.Value.DateTime)
            : null;
        int? duration = (DurationFilterInput.Value == null || DurationFilterInput.Value == 0)
            ? null : (int)DurationFilterInput.Value;
        bool? isOnline = null;
        if (OnlineFilterComboBox.SelectedItem is ComboBoxItem selectedOnline)
        {
            isOnline = selectedOnline.Content!.ToString() == "Online";
        }

        LoadCoursesWraper(language, level, startDate, endDate, duration, isOnline);
    }

    private void ResetCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = null;
        LevelFilterComboBox.SelectedItem = null;
        StartDateFromPicker.SelectedDate = null;
        StartDateToPicker.SelectedDate = null;
        DurationFilterInput.Value = 0;
        OnlineFilterComboBox.SelectedItem = null;
        LoadCoursesWraper();
    }

    private void DisableButtons()
    {
        CreateCourseButton.IsVisible = false;
        UpdateCourseButton.IsVisible = false;
        DeleteCourseButton.IsVisible = false;
        CancelCourseButton.IsVisible = false;
    }
}