using System.Collections.ObjectModel;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;


namespace LangSchool.Uix.Views;

public partial class ReleaseTeacherWindow : Window
{
    private TeacherService _teacherService;
    private CourseService _courseService;
    private ObservableCollection<Teacher> _teachers;
    private Teacher? _currentTeacher;
    private List<Course> _currentCourses;

    public ReleaseTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
        _courseService = new CourseService(new CourseDbRepository());
        _teachers = new ObservableCollection<Teacher>();
        _currentCourses = new List<Course>();

        TeachersGrid.ItemsSource = _teachers;

        TeacherViewModel.LoadAllTeachers(_teachers);

        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }

    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Teacher? selectedTeacher = TeachersGrid.SelectedItem as Teacher;
        if (selectedTeacher != null)
        {
            TeacherIdBox.Text = selectedTeacher.Id.ToString();
        }
    }

    private void LoadTeacherCoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!long.TryParse(TeacherIdBox.Text, out long teacherId))
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Neispravan ID predavača!", true);
            return;
        }

        try
        {
            _currentTeacher = _teacherService.GetAllTeachers().FirstOrDefault(teacher => teacher.Id == teacherId);

            if (_currentTeacher == null)
            {
                UserViewModel.ShowStatusMessage(StatusMessage, $"Predavač sa ID {teacherId} ne postoji!", true);
                ResetTeacherDisplay();
                return;
            }
            LoadTeacherCourses();
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void LoadTeacherCourses()
    {
        List<Course> allCourses = _courseService.GetCoursesByTeacher(_currentTeacher!.Id);
        _currentCourses = allCourses.Where(course => course.Status == CourseStatus.Scheduled || course.Status == CourseStatus.Active).ToList();

        CoursesPanel.Children.Clear();
        if (_currentCourses.Count == 0)
        {
            CoursesPanel.Children.Add(new TextBlock { Text = "Predavač nema aktivnih kurseva" });
            ReleaseButton.IsEnabled = true;
            ReplaceButton.IsEnabled = false;
        }
        else
        {
            CoursesPanel.Children.Add(new TextBlock { Text = $"Ukupno aktivnih kurseva: {_currentCourses.Count}", });

            foreach (Course course in _currentCourses)
            {
                var courseInfo = new TextBlock { Text = $"ID: {course.Id} | {course.Language} {course.LanguageLevel} | {course.StartDate:dd.MM.yyyy}" };
                CoursesPanel.Children.Add(courseInfo);
            }

            ReleaseButton.IsEnabled = false;
            ReplaceButton.IsEnabled = true;
        }
    }

    private void ReplaceTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!long.TryParse(CourseIdBox.Text, out long courseId))
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Neispravan ID kursa!", true);
            return;
        }

        if (!long.TryParse(NewTeacherIdBox.Text, out long newTeacherId))
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Neispravan ID novog predavača!", true);
            return;
        }

        try
        {
            _courseService.ReplaceTeacher(courseId, newTeacherId);
            UserViewModel.ShowStatusMessage(StatusMessage, $"Kurs {courseId} je zamenjen!", false);
            LoadTeacherCourses();
            CourseIdBox.Text = "";
            NewTeacherIdBox.Text = "";
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void ReleaseTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentTeacher == null)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Prvo učitajte predavača!", true);
            return;
        }

        if (_currentCourses.Count > 0)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, $"Ne možete osloboditi predavača dok ima {_currentCourses.Count} kurs/eva! Prvo zamenite sve kurseve.", true);
            return;
        }

        try
        {
            UserViewModel.ShowStatusMessage(StatusMessage, $" Predavač {_currentTeacher.Name} {_currentTeacher.Surname} je uspešno oslobođen!", false);

            TeacherViewModel.LoadAllTeachers(_teachers);
            ResetTeacherDisplay();
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ResetTeacherDisplay()
    {
        TeacherIdBox.Text = "";
        CourseIdBox.Text = "";
        NewTeacherIdBox.Text = "";
        CoursesPanel.Children.Clear();
        CoursesPanel.Children.Add(new TextBlock { Text = "Nema učitanog predavača" });
        _currentTeacher = null;
        _currentCourses.Clear();
        ReleaseButton.IsEnabled = false;
        ReplaceButton.IsEnabled = false;
    }
}