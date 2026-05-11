using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ProfileWindow : Window
{
    private readonly long _studentId;
    private readonly StudentService _studentService;

    public ProfileWindow(long studentId, StudentService? studentService = null)
    {
        InitializeComponent();
        _studentId = studentId;
        _studentService = studentService ?? new StudentService();
        this.Opened += (_, _) => SetUpPage();
    }

    private void SetUpPage()
    {
        Student student = _studentService.GetStudentById(_studentId);
        FirstNameBox.Text = student.Name;
        LastNameBox.Text = student.Surname;
        BirthDatePicker.SelectedDate = student.DateOfBirth;
        PhoneBox.Text = student.PhoneNumber;
        EmailBox.Text = student.EmailAddress;
        PasswordBox.Text = student.Password;
        SelectComboBoxByContent(GenderBox, MapGenderToDisplay(student.Gender));
        SelectComboBoxByContent(EducationBox, EducationLevelViewModel.ToString(student.EducationLevel));
        GenderBox.IsEnabled = false;
    }

    private void SaveChangesButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!CollectFormData(out var updatedStudent))
            return;
        try
        {
            _studentService.UpdateStudent(updatedStudent);
            new ProfileWindow(_studentId, _studentService).Show();
            Close();
        }
        catch (UserService.UserValidationException exception)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, exception.Message, isError: true);
        }
    }

    private void DeleteProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            _studentService.DeleteStudent(_studentId);
            NavigateToLogin();
        }
        catch (UserService.UserValidationException exception)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, exception.Message, isError: true);
        }
    }

    private void HomeButton_Click(object? sender, RoutedEventArgs e)
    {
        StudentHomeWindow homeWindow = new StudentHomeWindow(_studentId);
        homeWindow.Show();
        Close();
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();

    private bool CollectFormData(out Student student)
    {
        student = null;
        if (BirthDatePicker.SelectedDate == null)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Datum rođenja je obavezno polje", isError: true);
            return false;
        }

        if (EducationBox.SelectedItem is not ComboBoxItem selectedEducation)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Stručna sprema je obavezno polje.", isError: true);
            return false;
        }

        try
        {
            var education = EducationLevelViewModel.ToEnum(selectedEducation.Content?.ToString());
            var gender = TeacherHelper.GetGenderFromComboBox(GenderBox);
            var dateOfBirth = BirthDatePicker.SelectedDate.Value.DateTime;
            student = new Student(
                id: _studentId,
                name: FirstNameBox.Text ?? "",
                surname: LastNameBox.Text ?? "",
                gender: gender,
                dateOfBirth: dateOfBirth,
                phoneNumber: PhoneBox.Text ?? "",
                emailAddress: EmailBox.Text ?? "",
                password: PasswordBox.Text ?? "",
                educationLevel: education,
                penaltyPoints: 0,
                isBlocked: false
            );
            return true;
        }
        catch (ArgumentException exception)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, exception.Message, isError: true);
            return false;
        }
    }

    private string? ValidateField<T>(T? value, string fieldName)
    {
        if (value == null)
            return "Ovo polje mora biti popunjeno";

        if (value is string s && string.IsNullOrWhiteSpace(s))
            return "Ovo polje mora biti popunjeno";

        return null;
    }

    void ShowError(TextBlock errorBlock, string? message)
    {
        errorBlock.IsVisible = message != null;
    }

    private void HideError(TextBlock errorBlock)
    {
        errorBlock.IsVisible = false;
    }

    private static void SelectComboBoxByContent(ComboBox comboBox, string content)
    {
        foreach (ComboBoxItem item in comboBox.Items)
        {
            if (item.Content?.ToString() == content)
            {
                comboBox.SelectedItem = item;
                return;
            }
        }
    }

    private static string MapGenderToDisplay(Gender gender) => gender switch
    {
        Gender.Male => "Muski",
        Gender.Female => "Ženski",
        Gender.Other => "Ostalo",
        _ => throw new ArgumentOutOfRangeException(nameof(gender))
    };

    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_studentId, true);
        await window.ShowDialog(this);
    }
    private async void ExamButton_Click(object? sender, RoutedEventArgs e)
    {
        ExamSessionOverview examOverview = new ExamSessionOverview(_studentId, true);
        await examOverview.ShowDialog(this);
    }
}