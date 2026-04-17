
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;


namespace LangSchool.Uix.Views;

public partial class CourseFormWindow : Window
{
    private readonly long _teacherId;
    private readonly Course? _existingCourse;
    private readonly CourseService _courseService;

    public CourseFormWindow(long teacherId, Course? existingCourse)
    {
        _teacherId = teacherId;
        _existingCourse = existingCourse;
        _courseService = new CourseService(new CourseDbRepository());
        InitializeComponent();
        Title = existingCourse == null ? "Novi kurs" : "Izmena kursa";
        if (existingCourse != null)
        {
            LoadCourseDataIntoForm(existingCourse);
        }
    }

    private void LoadCourseDataIntoForm(Course course)
    {
        LanguageTextBox.Text = course.Language;
        LanguageLevelComboBox.SelectedIndex = (int)course.LanguageLevel;
        DurationInWeeksInput.Value = course.DurationInWeeks;
        StartDatePicker.SelectedDate = course.StartDate.ToDateTime(TimeOnly.MinValue);
        SetClassDaysCheckBoxes(course.ClassDays);
        if (course.IsOnline)
        {
            OnlineRadioButton.IsChecked = true;
            MaxStudentsPanel.IsVisible = false;
        }
        else
        {
            InPersonRadioButton.IsChecked = true;
            MaxStudentsPanel.IsVisible = true;
            MaxStudentsInput.Value = course.MaxStudents ?? throw new InvalidOperationException("Neophodno je uneti pozitivan broj učenika za časove koji se održavaju uživo.");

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
        MaxStudentsPanel.IsVisible = InPersonRadioButton.IsChecked == true;
    }
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => Close();

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        HideError();
        if (!TryCollectFormData(out var input))
        {
            return;
        }

        try
        {
            if (_existingCourse == null)
            {
                _courseService.CreateCourse(_teacherId, input.Language, input.Level, input.DurationInWeeks, input.Days,
                    input.StartDate, input.IsOnline, input.MaxStudents);
            }
            else
            {
                _courseService.UpdateCourse(_existingCourse.Id, _teacherId, input.Language, input.Level,
                    input.DurationInWeeks, input.Days, input.StartDate, input.IsOnline, input.MaxStudents);
            }

            Close();
        }
        catch (CourseService.CourseValidationException exception)
        {
            ShowError(exception.Message);
        }
    }

    private bool TryCollectFormData(out CourseFormInput formInput)
    {
        formInput = default;
        string language = LanguageTextBox.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(language))
        {
            ShowError("Unesite naziv stranog jezika");
            return false;
        }

        if (LanguageLevelComboBox.SelectedIndex < 0)
        {
            ShowError("Odaberite nivo stranog jezika ");
            return false;
        }

        if (StartDatePicker.SelectedDate == null)
        {
            ShowError("Odaberite datum početka kursa");
            return false;
        }

        var level = (LanguageLevel)LanguageLevelComboBox.SelectedIndex;
        var durationInWeeks = (int)(DurationInWeeksInput.Value ?? 1);
        var startDate = DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value.DateTime);
        var days = GetSelectedClassDays();
        var isOnline = OnlineRadioButton.IsChecked == true;
        int? maxStudents = null;
        if (!isOnline)
        {
            if (MaxStudentsInput.Value == null || MaxStudentsInput.Value <= 0)
            {
                ShowError("Za kurs koji se održava uživo neophodno je uneti maksimalan broj učenika.");
                return false;
            }

            maxStudents = (int)MaxStudentsInput.Value;
        }

        formInput = new CourseFormInput(language, level, durationInWeeks, startDate, days, isOnline, maxStudents);
        return true;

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