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

public partial class CourseOverviewWindow : Window
{
    private readonly CourseOverviewViewModel _viewModel;
    public CourseOverviewWindow(CourseOverviewViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        this.Opened += async (_, _) => await LoadCourses();
    }
   /*public CourseOverviewWindow(long userId,ICourseService courseService, ITeacherService teacherService, ICourseEnrollmentRepository enrollmentRepository, bool isStudent = false, bool isDirector = false)
    {
        InitializeComponent();
        _isStudent = isStudent;
        _isDirector = isDirector;
        _userId = userId;
        _courseService = courseService;
        _teacherService = teacherService;
        _enrollmentRepository = enrollmentRepository;
        _viewModel = new CourseOverviewViewModel(courseService, teacherService, enrollmentRepository, userId, isStudent, isDirector);
        DataContext = _viewModel;
        this.Opened += async (_, _) => await LoadCourses();

    }*/
    private async void OnWindowOpened(object? sender, EventArgs e)=>await LoadCourses();
    
    private async Task LoadCourses()
    {
        await _viewModel.LoadCourses();
        ClearSelection();
        if (_viewModel.IsStudentMode) DisableButtons();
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
        DeleteCourseButton.IsEnabled = true; //_viewModel.SelectedCourse != null;
        CourseDetailsButton.IsEnabled = true;
        if (_viewModel.IsDirectorMode && _viewModel.SelectedCourse != null) AssignTeacherButton.IsEnabled = !_viewModel.SelectedCourse.HasTeacher;
    }
    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        var formViewModel = new CourseFormViewModel(_viewModel.GetCourseService(), _viewModel.GetTeacherService(), _viewModel.GetUserId(), null, _viewModel.IsDirectorMode);
        var dialog = new CourseFormWindow(formViewModel);
        await dialog.ShowDialog(this);
        await LoadCourses();
    }
    private async void UpdateCourseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        var courseDto = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (courseDto == null) return;
        var formViewModel = new CourseFormViewModel(_viewModel.GetCourseService(), _viewModel.GetTeacherService(), _viewModel.GetUserId(), courseDto, false);
        var dialog = new CourseFormWindow(formViewModel);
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
            _viewModel.LevelFilter = Enum.Parse<LanguageLevel>(selectedLevel.Content!.ToString()!);
        else _viewModel.LevelFilter = null;
        _viewModel.StartDate = StartDateFromPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateFromPicker.SelectedDate.Value.DateTime)
            : null;
        _viewModel.EndDate = StartDateToPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateToPicker.SelectedDate.Value.DateTime)
            : null;
        _viewModel.DurationFilter = (DurationFilterInput.Value == null || DurationFilterInput.Value == 0)
            ? null
            : (int)DurationFilterInput.Value;
        if (OnlineFilterComboBox.SelectedItem is ComboBoxItem selectedOnline)
            _viewModel.IsOnlineFilter = selectedOnline.Content!.ToString() == "Online";
        else _viewModel.IsOnlineFilter = null;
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
            var dialog = new CourseWithdrawalRequestsWindow(withdrawalService, _viewModel.GetUserId(), courseId, $"{course.Language} {course.LanguageLevel}");
            await dialog.ShowDialog(this);
        }
    }
    private void CourseDetailsButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        var courseDto = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (courseDto == null) return;
        var detailsViewModel = new CourseDetailsViewModel(_viewModel.GetCourseService(), _viewModel.GetStudentService(), _viewModel.GetEnrollmentService(), _viewModel.GetEmailService(), courseDto, _viewModel.GetUserId());
        var courseDetailsWindow = new CourseDetailsWindow(detailsViewModel);
        courseDetailsWindow.Show();
        this.Close();
    }
    private async void AssignTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedCourse == null) return;
        if (_viewModel.SelectedCourse.HasTeacher) return;
        var course = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        var bestTeacher = _viewModel.GetTeacherService().GetTeachersByLanguageAndLevel(course.Language, course.LanguageLevel, course.ClassDays,course.StartDate, course.DurationInWeeks).FirstOrDefault();
        if (bestTeacher != null)
        {
            _viewModel.GetCourseService().ReplaceTeacher(course.Id, bestTeacher.Id);
            await LoadCourses();
            UserViewModel.ShowStatusMessage(StatusMessage, $"Predavač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen kursu.", isError: false);
        }
        else
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Nije pronađen odgovarajući predavač za ovaj kurs.", isError: true);
        }
    }
}
