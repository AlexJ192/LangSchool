using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class ProfileWindow : Window
{
    private readonly long _userId;
    private readonly StudentService _studentService;
    
    public ProfileWindow(long userId, StudentService? studentService = null)
    {
        InitializeComponent();
        _userId = userId;
        _studentService = studentService ?? new StudentService();
        this.Opened += (_, _) => SetUpPage();
    }

    private void SetUpPage()
    {
        Student student = null;
        student = _studentService.GetStudentById(_userId);

        FirstNameBox.Text = student.Name;
        LastNameBox.Text = student.Surname;
        BirthDatePicker.SelectedDate = student.BirthDay;
        PhoneBox.Text = student.PhoneNumber;
        EmailBox.Text = student.EmailAddress;
        PasswordBox.Text = student.Password;

        string gender = student.Gender switch
        {
            Gender.Male => "Muski",
            Gender.Female => "Zenski",
            Gender.Other => "Drugo",
            _ => throw new ArgumentException("Invalid status")
        };
        foreach (ComboBoxItem item in GenderBox.Items)
        {
            if (item.Content?.ToString() == gender)
            {
                GenderBox.SelectedItem = item;
                break;
            }
        }
        GenderBox.IsEnabled = false;
        
        foreach (ComboBoxItem item in EducationBox.Items)
        {
            if (item.Content?.ToString() == EducationLevelHelper.ToString(student.EducationLevel))
            {
                EducationBox.SelectedItem = item;
                break;
            }
        }
    }

    private void SaveChangesButton_Click(object? sender, RoutedEventArgs e)
    {
        //HideErrorWrapper();
        
        string? name = FirstNameBox.Text;
        string? surname = LastNameBox.Text;
        string? phone = PhoneBox.Text;
        string? password = PasswordBox.Text;
        string? email = EmailBox.Text;
        int penaltyPoints = 0;
        bool isBlocked = false;
        
        var genderChoice = (GenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        Gender gender = genderChoice switch
        {
            "Muski" => Gender.Male,
            "Zenski" => Gender.Female,
            "Drugo" => Gender.Other,
            _ => throw new ArgumentException("Invalid status")
        };
        
        DateTime birthDay = BirthDatePicker.SelectedDate?.DateTime ?? DateTime.Now;
        try
        {
            var education = EducationLevelHelper.ToEnum((EducationBox.SelectedItem as ComboBoxItem)?.Content?.ToString());
            Student student = new Student(_userId, name, surname, gender, birthDay, phone, email, password, education,
                penaltyPoints, isBlocked);
            StudentDbRepository repo = new StudentDbRepository();
            repo.Update(student);

            // refreshing this page after update
            ProfileWindow profileWindow = new ProfileWindow(_userId, _studentService);
            profileWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Greska: " + ex.Message, isError: true);
        }
    }

    private void DeleteProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            _studentService.DeleteStudent(_userId);
            LogInForm loginForm = new LogInForm();
            loginForm.Show();
            Close();
        }
        catch (Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Greska: " + ex.Message, isError: true);
        }
    }

    private void HomeButton_Click(object? sender, RoutedEventArgs e)
    {
        StudentHomeWindow homeWindow = new StudentHomeWindow(_userId);
        homeWindow.Show();
        Close();
    }

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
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

    private void HideErrorWrapper()
    {
        HideError(NameErrorTextBox);
        HideError(SurnameErrorTextBox);
        HideError(GenderErrorTextBox);
        HideError(BirthDayErrorTextBox);
        HideError(PhoneErrorTextBox);
        // HideError(UsernameErrorTextBox);
        HideError(EmailErrorTextBox);
        HideError(PasswordErrorTextBox);
        HideError(EducationErrorTextBox);
    }

    private async void CoursesButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CourseOverviewWindow(_userId, true);
        await window.ShowDialog(this);
    }
    private async void ExamButton_Click(object? sender, RoutedEventArgs e)
    {
        ExamSessionOverview examOverview = new ExamSessionOverview(_userId, true);
        await examOverview.ShowDialog(this);
    }
}