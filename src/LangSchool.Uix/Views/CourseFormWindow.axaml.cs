using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseFormWindow : Window
{
    private readonly CourseFormViewModel _viewModel;
    private readonly bool _isDirectorMode;
    private readonly TeacherService _teacherService;

    public CourseFormWindow( CourseOverviewViewModel parentViewModel,long teacherId, Course? existingCourse=null, bool isDirectorMode = false)
    {
        InitializeComponent();
        _isDirectorMode = isDirectorMode;
        _viewModel = new CourseFormViewModel(parentViewModel.CourseService, teacherId, existingCourse, isDirectorMode);
        _teacherService = new TeacherService(new TeacherDbRepository());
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
            if (_viewModel.IsOnline)
                OnlineRadioButton.IsChecked = true;
            else 
                InPersonRadioButton.IsChecked = true;
            if (_viewModel.MaxStudents.HasValue)
                MaxStudentsInput.Value = _viewModel.MaxStudents.Value;
        }
    }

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

        if (_isDirectorMode)
        {
            var qualifiedTeachers = _teacherService.GetTeachersByLanguageAndLevel(_viewModel.Language, _viewModel.SelectedLevel, _viewModel.SelectedDays, DateOnly.FromDateTime(_viewModel.StartDate!.Value),  _viewModel.DurationInWeeks);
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
        var checkBoxes = new[]
        {
            (MondayCheckBox, ClassDays.Monday),
            (TuesdayCheckBox, ClassDays.Tuesday),
            (WednesdayCheckBox, ClassDays.Wednesday),
            (ThursdayCheckBox, ClassDays.Thursday),
            (FridayCheckBox, ClassDays.Friday),
            (SaturdayCheckBox, ClassDays.Saturday),
            (SundayCheckBox, ClassDays.Sunday)
        };
        foreach (var (checkBox, day) in checkBoxes)
        {
            if (checkBox.IsChecked == true)
            {
                days |= day;
            }
        }

        return days;
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.IsVisible = true;
    }
    private void HideError()
    {
        ErrorTextBlock.IsVisible = false;
    }
    internal readonly record struct CourseFormInput(
        string Language,
        LanguageLevel Level,
        int DurationInWeeks,
        DateOnly StartDate,
        ClassDays Days,
        bool IsOnline,
        int? MaxStudents
    );
}