using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;
 
public class TopStudentsNotificationViewModel : BaseViewModel
{
    private readonly TopStudentsNotificationService _notificationService;
    private List<Course> _finishedCourses;
    
    public ObservableCollection<CourseDisplayItem> Courses { get; } = new();
    public ObservableCollection<StudentPerformance> TopStudents { get; } = new();
    
    private CourseDisplayItem? _selectedCourse;
    public CourseDisplayItem? SelectedCourse
    {
        get => _selectedCourse;
        set
        { _selectedCourse = value; if (value != null) LoadTopStudents(); }
    }
    
    private bool _prioritizeKnowledge = true;
    public bool PrioritizeKnowledge
    {
        get => _prioritizeKnowledge;
        set { _prioritizeKnowledge = value; if (_selectedCourse != null) LoadTopStudents(); }
    }
    
    public bool PrioritizeActivity => !_prioritizeKnowledge;
    public string Message { get; private set; } = string.Empty;
    public bool IsError { get; private set; }
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    public bool CanSend => TopStudents.Count > 0;
    
    public TopStudentsNotificationViewModel(TopStudentsNotificationService notificationService)
    {
        _notificationService = notificationService;
        LoadCourses();
    }
    
    private void LoadCourses()
    {
        _finishedCourses = _notificationService.GetFinishedCourses();
        Courses.Clear();
        foreach (var course in _finishedCourses)
        {
            Courses.Add(new CourseDisplayItem { Id = course.Id, Name = $"{course.Language} {course.LanguageLevel} - {course.StartDate:dd.MM.yyyy}" });
        }
        if (Courses.Count == 0)
        {
            Message = "Trenutno nema završenih kurseva.";
            IsError = true;
        }
    }
    
    private void LoadTopStudents()
    {
        if (_selectedCourse == null) return;
        var students = _notificationService.GetTopStudents(_selectedCourse.Id, _prioritizeKnowledge);
        TopStudents.Clear();
        foreach (var student in students)
        {
            TopStudents.Add(student);
        }
        Message = string.Empty;
        IsError = false;
    }
    public async Task SendNotificationsAsync()
    {
        if (_selectedCourse == null)
        {
            Message = "Molimo Vas odaberite kurs.";
            IsError = true;
            return;
        }
        await _notificationService.SendCongratulatoryEmailToTopStudents(_selectedCourse.Id, _prioritizeKnowledge, ShowStatusMessage);
    }
    private void ShowStatusMessage(string message, bool isError)
    {
        Message = message;
        IsError = isError;
    }
    public void OnCourseSelected()
    {
        if (_selectedCourse != null) LoadTopStudents();
    }

    public void OnPriorityChanged()
    {
        if (_selectedCourse != null) LoadTopStudents();
    }
}

public class CourseDisplayItem
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}