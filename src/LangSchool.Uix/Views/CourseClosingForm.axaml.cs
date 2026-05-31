using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.Views;

public partial class CourseClosingForm : Window
{
    private readonly long _courseId;
    private readonly ICourseService _courseService;
    public CourseDisplayDto _course;
    public CourseClosingForm(long courseId, ICourseService? courseService = null)
    {
        InitializeComponent();
        _courseId = courseId;
        _courseService = courseService ?? new CourseService();
        _course = _courseService.GetExistingCourse(_courseId);
        ClosingDatePicker.SelectedDate = DateTime.Today.AddDays(7);
        if (_course.LanguageLevel == LanguageLevel.C2)
        {
            NextLevelButton.IsEnabled = false;
            NextLevelButton.IsVisible = false;
        }
    }
    private bool IsDateValid()
    {
        if (ClosingDatePicker.SelectedDate == null) return false;
        var selectedDate = ClosingDatePicker.SelectedDate.Value.Date;
        return selectedDate >= DateTime.Today.AddDays(7);
    }
    private void SameLevelButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            InsertIntoDb(_course.LanguageLevel);
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }
    private void NextLevelButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            LanguageLevel level = (LanguageLevel)((int)_course.LanguageLevel + 1);
            InsertIntoDb(level);
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.Message);
        }
    }
    private void InsertIntoDb(LanguageLevel langLevel)
    {
        if (!IsDateValid())
        { 
            ErrorDialog.ShowError(this, "Datum mora biti najmanje 7 dana u budućnosti.");
            return;
        }
        try
        {
            DateOnly startDate = DateOnly.FromDateTime(ClosingDatePicker.SelectedDate.Value.DateTime);
            var newCourseDto = new CourseDisplayDto { Id = 0, TeacherId = _course.TeacherId, Language = _course.Language, LanguageLevel = langLevel, DurationInWeeks = _course.DurationInWeeks, ClassDays = _course.ClassDays, StartDate = startDate, IsOnline = _course.IsOnline, MaxStudents = _course.MaxStudents, Status = CourseStatus.Scheduled, CreatedByDirector = _course.CreatedByDirector };
            _courseService.RescheduleFinishedCourse(newCourseDto);
            PopupWindow.ShowMessage(this, "Uspesno zatvaranje", "Kurs je uspesno zatvoren i novi kurs je uspesno dodat.");
            this.Close(true);
        }
        catch (Exception exception)
        {
            ErrorDialog.ShowError(this, exception.ToString());
        }
    }
}