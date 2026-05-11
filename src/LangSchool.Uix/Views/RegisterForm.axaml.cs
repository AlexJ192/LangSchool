using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using Avalonia.Media;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class RegisterForm : Window
{
    private readonly StudentService _studentService;

    public RegisterForm()
    {
        InitializeComponent();
        _studentService = new StudentService();
    }

    private void CancleButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm logInForm = new LogInForm();
        logInForm.Show();
        this.Close();
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!CollectFormData(out var student))
            return;
        try
        {
            _studentService.RegisterStudent(student);
            NavigateToLogin();
        }
        catch (UserService.UserValidationException exception)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, exception.Message, isError: true);
        }
        catch (Exception exception)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Već postoji uneti email. Unesite drugi", isError: true);
        }
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();

    private bool CollectFormData(out Student? student)
    {
        student = null!;
        if (BirthDatePicker.SelectedDate == null)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Datum rođenja je obavezno polje", isError: true);
            return false;
        }

        if (EducationBox.SelectedItem is not ComboBoxItem selectedEducation)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Stručna sprema je obavezno polje", isError: true);
            return false;
        }

        try
        {
            var education = EducationLevelViewModel.ToEnum(selectedEducation.Content?.ToString());
            var gender = TeacherHelper.GetGenderFromComboBox(GenderBox);
            var dateOfBirth = BirthDatePicker.SelectedDate.Value.DateTime;
            student = new Student(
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

    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
}