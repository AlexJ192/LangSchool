using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using Avalonia.Media;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class RegisterForm : Window
{
    private readonly StudentService _studentRepository;

    public RegisterForm(PostDbRepository? postRepository = null)
    {
        InitializeComponent();
        _studentRepository = new StudentService();
    }

    private void CancleButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm logInForm = new LogInForm();
        logInForm.Show();
        this.Close();
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        HideErrorWrapper();
        
        string? name = FirstNameBox.Text;
        string? surname = LastNameBox.Text;
        string? phone = PhoneBox.Text;
        string? password = PasswordBox.Text;
        string? email = EmailBox.Text;
        int penaltyPoints = 0;
        bool isBlocked = false;
        
        var genderChoice = (GenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        Gender gender = TeacherHelper.GetGenderFromComboBox(GenderBox);

        DateTime birthDay = BirthDatePicker.SelectedDate?.DateTime ?? DateTime.Now;

        try
        {
            var education = EducationLevelHelper.ToEnum((EducationBox.SelectedItem as ComboBoxItem)?.Content?.ToString());
            Student student = new Student(name, surname, gender, birthDay, phone, email, password, education,
                penaltyPoints, isBlocked);
            _studentRepository.CreateStudent(student);
            LogInForm logInForm = new LogInForm();
            logInForm.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Greska: " + ex.Message, isError: true);
        }
        
        /*var nameError = ValidateField(name, "Ime");
        var surnameError = ValidateField(surname, "Prezime");
        var genderError = ValidateField(gender, "Pol");
        var birthError = ValidateField(birthDay, "Datum rodjenja");
        var phoneError = ValidateField(phone, "Telefon");
        // var usernameError = ValidateField(username, "Username");
        var emailError = ValidateField(email, "Email");
        var passwordError = ValidateField(password, "Sifra");
        var educationError = ValidateField(education, "Strucna sprema");
        
        ShowError(NameErrorTextBox, nameError);
        ShowError(SurnameErrorTextBox, surnameError);
        ShowError(GenderErrorTextBox, genderError);
        ShowError(BirthDayErrorTextBox, birthError);
        ShowError(PhoneErrorTextBox, phoneError);
        // ShowError(UsernameErrorTextBox, usernameError);
        ShowError(EmailErrorTextBox, emailError);
        ShowError(PasswordErrorTextBox, passwordError);
        ShowError(EducationErrorTextBox, educationError);
        
        bool emailExists = _userRepository.EmailExists(email);
        MatchingEmailsErrorTextBox.IsVisible = emailExists;
        
        if (nameError == null &&
            surnameError == null &&
            genderError == null &&
            birthError == null &&
            phoneError == null &&
            // usernameError == null &&
            emailError == null &&
            passwordError == null &&
            educationError == null &&
            !emailExists)
        {
            
            
            
        }*/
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
}