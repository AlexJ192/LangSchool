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
    private readonly bool _isDirector;
    private readonly long _userId;
   

    public CourseOverviewWindow(long userId, bool isStudent = false, bool isDirector = false)
    {
        InitializeComponent();
        _isStudent = isStudent;
        _isDirector = isDirector;
        _userId = userId;
        var courseService = new CourseService(new CourseDbRepository());
        var enrollmentRepository = new CourseEnrollmentDbRepository();
        _viewModel = new CourseOverviewViewModel(courseService, enrollmentRepository, userId, isStudent, _isDirector);
        DataContext = _viewModel;
        this.Opened += async (_, _) => await LoadCourses();

    }

    private async void OnWindowOpened(object? sender, EventArgs e)
    {
        await LoadCourses();
    }

    private async Task LoadCourses()
    {
        await _viewModel.LoadCourses();
        ClearSelection();
        if (_isStudent)
        {
            DisableButtons();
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
        CourseDetailsButton.IsEnabled = false;
    }

    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedCourse = CoursesDataGrid.SelectedItem as CourseViewModel;
        bool canUpdate = _viewModel.SelectedCourse?.CanBeUpdated ?? false;
        UpdateCourseButton.IsEnabled = canUpdate;
        CancelCourseButton.IsEnabled = canUpdate;
        DeleteCourseButton.IsEnabled = _viewModel.SelectedCourse != null;
        CourseDetailsButton.IsEnabled = true;
        if (_isDirector && _viewModel.SelectedCourse != null)
        {
            AssignTeacherButton.IsEnabled = !_viewModel.SelectedCourse.HasTeacher;
        }
    }

    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new CourseFormWindow(_viewModel,_userId, existingCourse: null, isDirectorMode: _isDirector);
        await dialog.ShowDialog(this);
        await LoadCourses();
    }

    private async void UpdateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        var courseService = new CourseService(new CourseDbRepository());
        var course = courseService.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        var dialog = new CourseFormWindow(_viewModel,_userId, existingCourse: course);
        await dialog.ShowDialog(this);
        await LoadCourses();
    }

    private async void CancelCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda otkazivanja", message: $"Da li ste sigurni da želite da otkažeze kurs '{_viewModel.SelectedCourse.Language} {_viewModel.SelectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
        await _viewModel.CancelCourse(_viewModel.SelectedCourse.Id);
        await LoadCourses();

    }

    private async void DeleteCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda brisanja", message: $"Da li ste sigurni da želite da obrišete kurs '{_viewModel.SelectedCourse.Language} {_viewModel.SelectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
        await _viewModel.DeleteCourse(_viewModel.SelectedCourse.Id);
        await LoadCourses();
    }

    private async void EnrollCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is long courseId) await _viewModel.RequestEnrollment(courseId);
        
    }

    private async void CancelEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        if(sender is Button button && button.Tag is long courseId) await _viewModel.CancelEnrollment(courseId);
    }

    private void SearchCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.LanguageFilter =
            string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? "" : LanguageFilterBox.Text.Trim();
        
        if (LevelFilterComboBox.SelectedItem is ComboBoxItem selectedLevel)
        {
            _viewModel.LevelFilter = Enum.Parse<LanguageLevel>(selectedLevel.Content!.ToString()!);
        }
        else
        {
            _viewModel.LevelFilter = null;
        }
        _viewModel.StartDate= StartDateFromPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(StartDateFromPicker.SelectedDate.Value.DateTime) : null;
        _viewModel.EndDate = StartDateToPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(StartDateToPicker.SelectedDate.Value.DateTime) : null;
        _viewModel.DurationFilter = (DurationFilterInput.Value == null || DurationFilterInput.Value == 0) ? null : (int)DurationFilterInput.Value;
        if (OnlineFilterComboBox.SelectedItem is ComboBoxItem selectedOnline)
        {
            _viewModel.IsOnlineFilter = selectedOnline.Content!.ToString() == "Online";
        }
        else
        {
            _viewModel.IsOnlineFilter = null;
        }
        _ = _viewModel.LoadCourses();
    }

    private void ResetCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = null;
        LevelFilterComboBox.SelectedItem = null;
        StartDateFromPicker.SelectedDate = null;
        StartDateToPicker.SelectedDate = null;
        DurationFilterInput.Value = 0;
        OnlineFilterComboBox.SelectedItem = null;
        _viewModel.ResetFilters();
        _ = _viewModel.LoadCourses();
    }

    private void DisableButtons()
    {
        CreateCourseButton.IsVisible = false;
        UpdateCourseButton.IsVisible = false;
        DeleteCourseButton.IsVisible = false;
        CancelCourseButton.IsVisible = false;
        CourseDetailsButton.IsVisible = false;
    }
    private async void ViewWithdrawalRequestsButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long courseId)
        {
            var course = _viewModel.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course == null) return;
            var withdrawalService = new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentDbRepository());
            var dialog = new CourseWithdrawalRequestsWindow(withdrawalService, _userId, courseId, $"{course.Language} {course.LanguageLevel}");
            await dialog.ShowDialog(this);
        }
    }

    private void CourseDetailsButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        CourseService courseService = new CourseService();
        var course = courseService.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        this.Close();
        var courseDetailsWindow = new CourseDetailsWindow(course, _userId);
        courseDetailsWindow.Show();
    }
    
    private async void AssignTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        if (_viewModel.SelectedCourse.HasTeacher) return;
        
        var course = _viewModel.CourseService.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
    
        var teacherService = new TeacherService(new TeacherDbRepository());
        var bestTeacher = teacherService.GetTeachersByLanguageAndLevel(course.Language, course.LanguageLevel, course.ClassDays,course.StartDate, course.DurationInWeeks).FirstOrDefault();
    
        if (bestTeacher != null)
        {
            _viewModel.CourseService.ReplaceTeacher(course.Id, bestTeacher.Id);
            await LoadCourses();
            UserViewModel.ShowStatusMessage(StatusMessage, $"Predavač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen kursu.", isError: false);
        }
        else
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Nije pronađen odgovarajući predavač za ovaj kurs.", isError: true);
        }
    }
}
