using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;
namespace LangSchool.Uix.Views;
public partial class CourseOverviewWindow : Window {
    private readonly CourseOverviewViewModel _viewModel;
    public CourseOverviewWindow(CourseOverviewViewModel viewModel) {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        _viewModel.PaginationChanged += UpdatePaginationButtons;
        this.Opened += async (_, _) => await LoadCourses(); }
    private async void OnWindowOpened(object? sender, EventArgs e)=>await LoadCourses();
    private async Task LoadCourses() {
        _viewModel.LoadCourses();
        UpdatePaginationButtons();
        ClearSelection();
        if (_viewModel.IsStudentMode) DisableButtons(); }
    private void ClearSelection() {
        CoursesDataGrid.SelectedItem = null;
        UpdateCourseButton.IsEnabled = false;
        CancelCourseButton.IsEnabled = false;
        DeleteCourseButton.IsEnabled = false;
        CourseDetailsButton.IsEnabled = false; }
    private void HandleCourseSelection(object? sender, SelectionChangedEventArgs e) {
        _viewModel.SelectedCourse = CoursesDataGrid.SelectedItem as CourseViewModel;
        if (_viewModel.SelectedCourse == null) {
            UpdateCourseButton.IsEnabled = false;
            CancelCourseButton.IsEnabled = false;
            DeleteCourseButton.IsEnabled = false;
            CourseDetailsButton.IsEnabled = false; return; }
        bool canUpdate = _viewModel.SelectedCourse.CanBeUpdated;
        UpdateCourseButton.IsEnabled = canUpdate;
        CancelCourseButton.IsEnabled = canUpdate;
        DeleteCourseButton.IsEnabled = true;  
        CourseDetailsButton.IsEnabled = true;
        if (_viewModel.IsDirectorMode && _viewModel.SelectedCourse != null) AssignTeacherButton.IsEnabled = !_viewModel.SelectedCourse.HasTeacher; }
    private async void CreateCourseButton_Click(object? sender, RoutedEventArgs e) {
        var formViewModel = new CourseFormViewModel(_viewModel.GetCourseService(), _viewModel.GetTeacherService(), _viewModel.GetUserId(), null, _viewModel.IsDirectorMode);
        var dialog = new CourseFormWindow(formViewModel);
        await dialog.ShowDialog(this);
        await LoadCourses(); }
    private async void UpdateCourseButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        var courseDto = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (courseDto == null) return;
        var formViewModel = new CourseFormViewModel(_viewModel.GetCourseService(), _viewModel.GetTeacherService(), _viewModel.GetUserId(), courseDto, false);
        var dialog = new CourseFormWindow(formViewModel);
        await dialog.ShowDialog(this);
        await LoadCourses(); }
    private async void CancelCourseButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda otkazivanja", message: $"Da li ste sigurni da želite da otkažeze kurs '{_viewModel.SelectedCourse.Language} {_viewModel.SelectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
        await _viewModel.Management.CancelCourse(_viewModel.SelectedCourse.Id);
        await LoadCourses(); }
    private async void DeleteCourseButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        bool confirmed = await ConformationDialog.ShowAsync(this, title: "Potvrda brisanja", message: $"Da li ste sigurni da želite da obrišete kurs '{_viewModel.SelectedCourse.Language} {_viewModel.SelectedCourse.LanguageLevel}' ?");
        if (!confirmed) return;
        await _viewModel.Management.DeleteCourse(_viewModel.SelectedCourse.Id);
        await LoadCourses(); }
    private  void EnrollCourseButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button button && button.Tag is long courseId) _viewModel.Enrollment.RequestEnrollment(courseId); }
    private void CancelEnrollmentButton_Click(object? sender, RoutedEventArgs e) {
        if(sender is Button button && button.Tag is long courseId) _viewModel.Enrollment.CancelEnrollment(courseId); }
    private void SearchCourseButton_Click(object? sender, RoutedEventArgs e) {
        _viewModel.Filters.LanguageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? "" : LanguageFilterBox.Text.Trim();
        if (LevelFilterComboBox.SelectedItem is ComboBoxItem selectedLevel) _viewModel.Filters.LevelFilter = Enum.Parse<LanguageLevel>(selectedLevel.Content!.ToString()!);
        else _viewModel.Filters.LevelFilter = null; 
        _viewModel.Filters.StartDate = StartDateFromPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(StartDateFromPicker.SelectedDate.Value.DateTime) : null;
        _viewModel.Filters.EndDate = StartDateToPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(StartDateToPicker.SelectedDate.Value.DateTime) : null;
        _viewModel.Filters.DurationFilter = (DurationFilterInput.Value == null || DurationFilterInput.Value == 0) ? null : (int)DurationFilterInput.Value;
        if (OnlineFilterComboBox.SelectedItem is ComboBoxItem selectedOnline) _viewModel.Filters.IsOnlineFilter = selectedOnline.Content!.ToString() == "Online";
        else _viewModel.Filters.IsOnlineFilter = null;
        _viewModel.LoadCourses(); }
    private void ResetCourseButton_Click(object? sender, RoutedEventArgs e) {
        LanguageFilterBox.Text = null;
        LevelFilterComboBox.SelectedItem = null;
        StartDateFromPicker.SelectedDate = null;
        StartDateToPicker.SelectedDate = null;
        DurationFilterInput.Value = 0;
        OnlineFilterComboBox.SelectedItem = null;
        _viewModel.ResetFilters();
        _viewModel.LoadCourses(); }
    private void DisableButtons() {
        CreateCourseButton.IsVisible = false;
        UpdateCourseButton.IsVisible = false;
        DeleteCourseButton.IsVisible = false;
        CancelCourseButton.IsVisible = false;
        CourseDetailsButton.IsVisible = false; }
    private async void ViewWithdrawalRequestsButton_Click(object? sender, RoutedEventArgs e) {
        if (sender is Button btn && btn.Tag is long courseId) {
            var course = _viewModel.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course == null) return;
            var withdrawalService = new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentQueryRepository());
            var dialog = new CourseWithdrawalRequestsWindow(withdrawalService, _viewModel.GetUserId(), courseId, $"{course.Language} {course.LanguageLevel}");
            await dialog.ShowDialog(this); } }
    private void CourseDetailsButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        var courseDto = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (courseDto == null) return;
        var detailsViewModel = new CourseDetailsViewModel( _viewModel.GetCourseService(), _viewModel.GetTeacherService(), _viewModel.GetStudentService(), _viewModel.GetEnrollmentService(), _viewModel.GetEmailService(), courseDto, _viewModel.GetUserId(),_viewModel.GetCourseEnrollmentService());
        var courseDetailsWindow = new CourseDetailsWindow(detailsViewModel);
        courseDetailsWindow.Show();
        this.Close(); }
    private async void AssignTeacherButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        if (_viewModel.SelectedCourse.HasTeacher) return;
        var course = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        var bestTeacher = _viewModel.GetTeacherService().GetTeachersByLanguageAndLevel(course.Language, course.LanguageLevel, course.ClassDays,course.StartDate, course.DurationInWeeks).FirstOrDefault();
        if (bestTeacher != null) {
            _viewModel.GetTeacherService().ReplaceTeacher(course.Id, bestTeacher.Id);
            var undoRedoActionCsvRepository = new UndoRedoActionCsvRepository();
            var action = new UndoRedoAction("AssignTeacherToCourse", "Course", course.Id, 0, bestTeacher.Id, false, DateTime.Now);
            undoRedoActionCsvRepository.InsertAction(action);
            await LoadCourses();
            UserViewModel.ShowStatusMessage(StatusMessage, $"Predavač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen kursu.", isError: false);
        }else { UserViewModel.ShowStatusMessage(StatusMessage, "Nije pronađen odgovarajući predavač za ovaj kurs.", isError: true); } }
    private void FirstPageButton_Click(object? sender, RoutedEventArgs e) =>_viewModel.Pagination.FirstPage();
    private void PreviousPageButton_Click(object? sender, RoutedEventArgs e)=>_viewModel.Pagination.PreviousPage();
    private void NextPageButton_Click(object? sender, RoutedEventArgs e)=>_viewModel.Pagination.NextPage();
    private void LastPageButton_Click(object? sender, RoutedEventArgs e)=>_viewModel.Pagination.LastPage();
    private void ItemsPerPage_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        if (sender is ComboBox comboBox && comboBox.SelectedItem is int itemsPerPage) _viewModel.Pagination.ItemsPerPage = itemsPerPage; }
    private void SortByLanguage_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.Language); _viewModel.RefreshDisplay(); }
    private void SortByLevel_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.LanguageLevel); _viewModel.RefreshDisplay(); }
    private void SortByStartDate_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.StartDate); _viewModel.RefreshDisplay(); }
    private void SortByDuration_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.DurationInWeeks); _viewModel.RefreshDisplay(); }
    private void SortByOnline_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.IsOnline); _viewModel.RefreshDisplay(); }
    private void SortByStatus_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.Status); _viewModel.RefreshDisplay(); }
    private void SortByDays_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.ClassDays); _viewModel.RefreshDisplay(); }
    private void SortByMaxStudents_Click(object? sender, RoutedEventArgs e) { _viewModel.Sorting.SortBy(CourseSortField.MaxStudents); _viewModel.RefreshDisplay(); }
    private void UpdatePaginationButtons() {
        FirstPageBtn.IsEnabled = _viewModel.Pagination.CanGoPrevious;
        PreviousPageBtn.IsEnabled = _viewModel.Pagination.CanGoPrevious;
        NextPageBtn.IsEnabled = _viewModel.Pagination.CanGoNext;
        LastPageBtn.IsEnabled = _viewModel.Pagination.CanGoNext;
        UpdatePageInfo(); }
    private void UpdatePageInfo() {
        PageInfoTextBlock.Text = $"Strana {_viewModel.Pagination.CurrentPage} od {_viewModel.Pagination.TotalPages}"; } 
    private async void UndoTeacherButton_Click(object? sender, RoutedEventArgs e) {
        if (_viewModel.SelectedCourse == null) return;
        if (!_viewModel.SelectedCourse.HasTeacher) return;
        var course = _viewModel.GetCourseById(_viewModel.SelectedCourse.Id);
        if (course == null) return;
        _viewModel.GetTeacherService().UndoTeacher(course.Id);
        await LoadCourses();
        UserViewModel.ShowStatusMessage(StatusMessage, $"Predavač više ne predaje kursu.", isError: false);
    }
}
