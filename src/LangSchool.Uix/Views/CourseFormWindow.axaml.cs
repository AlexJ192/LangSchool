using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseFormWindow : Window
{
    private readonly CourseFormViewModel _viewModel;
  
    public CourseFormWindow(CourseFormViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        Title = _viewModel.Title;
        MaxStudentsPanel.IsVisible = !_viewModel.IsOnline;
        if (_viewModel.IsEditMode)
        {
            LanguageTextBox.Text = _viewModel.Language;
            LanguageLevelComboBox.SelectedIndex = (int)_viewModel.SelectedLevel;
            DurationInWeeksInput.Value = _viewModel.DurationInWeeks;
            StartDatePicker.SelectedDate = _viewModel.StartDate;
            SetClassDaysCheckBoxes(_viewModel.SelectedDays);
            if (_viewModel.IsOnline) OnlineRadioButton.IsChecked = true;
            else InPersonRadioButton.IsChecked = true;
            if (_viewModel.MaxStudents.HasValue) MaxStudentsInput.Value = _viewModel.MaxStudents.Value;
        }
    }
    /*public CourseFormWindow(ICourseService courseService,ITeacherService teacherService,long teacherId, CourseDisplayDto? existingCourse=null, bool isDirectorMode = false)
    {
        InitializeComponent();
        _isDirectorMode = isDirectorMode;
        _courseService = courseService;
        _teacherService = teacherService;
        _viewModel = new CourseFormViewModel(courseService, teacherService, teacherId, existingCourse, isDirectorMode);
        DataContext = _viewModel;
        Title = _viewModel.Title;
        MaxStudentsPanel.IsVisible = !_viewModel.IsOnline;
        if (existingCourse != null)
        {
            LanguageTextBox.Text = _viewModel.Language;
            LanguageLevelComboBox.SelectedIndex = (int)_viewModel.SelectedLevel;
            DurationInWeeksInput.Value = _viewModel.DurationInWeeks;
            StartDatePicker.SelectedDate = _viewModel.StartDate;
            SetClassDaysCheckBoxes(existingCourse.ClassDays);
            if (_viewModel.IsOnline) OnlineRadioButton.IsChecked = true;
            else InPersonRadioButton.IsChecked = true;
            if (_viewModel.MaxStudents.HasValue) MaxStudentsInput.Value = _viewModel.MaxStudents.Value;
        }
    }*/
    private void SetClassDaysCheckBoxes(ClassDays days)
    {
        MondayCheckBox.IsChecked = days.HasFlag(ClassDays.Monday);
        TuesdayCheckBox.IsChecked = days.HasFlag(ClassDays.Tuesday);
        WednesdayCheckBox.IsChecked = days.HasFlag(ClassDays.Wednesday);
        ThursdayCheckBox.IsChecked = days.HasFlag(ClassDays.Thursday);
        FridayCheckBox.IsChecked = days.HasFlag(ClassDays.Friday);
        SaturdayCheckBox.IsChecked = days.HasFlag(ClassDays.Saturday);
        SundayCheckBox.IsChecked = days.HasFlag(ClassDays.Sunday);
    }
    private void UpdateMaxStudentsPanelVisibility(object? sender, RoutedEventArgs e)
    {
        var isOnline = OnlineRadioButton.IsChecked == true;
        MaxStudentsPanel.IsVisible = !isOnline;
        _viewModel.IsOnline = isOnline;
    }
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => Close();

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Language = LanguageTextBox.Text?.Trim() ?? "";
        _viewModel.SelectedLevel = (LanguageLevel)LanguageLevelComboBox.SelectedIndex;
        _viewModel.DurationInWeeks = (int)(DurationInWeeksInput.Value ?? 1);
        _viewModel.StartDate = StartDatePicker.SelectedDate?.DateTime;
        _viewModel.IsOnline = OnlineRadioButton.IsChecked == true;
        _viewModel.SelectedDays = GetSelectedClassDays();  
        MaxStudentsPanel.IsVisible = !_viewModel.IsOnline;
        if (_viewModel.IsOnline)
        {
            _viewModel.MaxStudents = null;
            MaxStudentsInput.Value = null;
        }
        else
        {
            _viewModel.MaxStudents = (int)(MaxStudentsInput.Value ?? 0);
           
        }
        if (_viewModel.IsDirectorMode)
        {
            var qualifiedTeachers = _viewModel.TeacherService.GetTeachersByLanguageAndLevel(_viewModel.Language, _viewModel.SelectedLevel, _viewModel.SelectedDays, DateOnly.FromDateTime(_viewModel.StartDate!.Value),  _viewModel.DurationInWeeks);
            if (qualifiedTeachers.Any())
            {
                var bestTeacher = qualifiedTeachers.First();
                _viewModel.TeacherId = bestTeacher.Id;
            }
            else
            {
                ShowError("Nije pronađen nijedan kompetentan predavač.");
                return;
            }
        }
        if (_viewModel.Save())
        {
            Close();
        }
        else
        {
            ShowError(_viewModel.ErrorMessage);
        }
    }
    private ClassDays GetSelectedClassDays()
    {
        var days = ClassDays.None;
        var checkBoxes = new[] { (MondayCheckBox, ClassDays.Monday), (TuesdayCheckBox, ClassDays.Tuesday), (WednesdayCheckBox, ClassDays.Wednesday), (ThursdayCheckBox, ClassDays.Thursday), (FridayCheckBox, ClassDays.Friday), (SaturdayCheckBox, ClassDays.Saturday), (SundayCheckBox, ClassDays.Sunday) };
        foreach (var (checkBox, day) in checkBoxes)
        {
            if (checkBox.IsChecked == true) days |= day;
        }
        return days;
    }
    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.IsVisible = true;
    }
    
}