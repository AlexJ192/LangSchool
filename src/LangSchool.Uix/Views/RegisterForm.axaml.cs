using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Uix.Views;

public partial class RegisterForm : Window
{
    private readonly UserDbRepository _userRepository;
    private readonly StudentDbRepository _studentRepository;

    public RegisterForm(PostDbRepository? postRepository = null)
    {
        InitializeComponent();
        _studentRepository = new StudentDbRepository();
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
        // string? username = UsernameBox.Text;
        string? email = EmailBox.Text;
        
        var genderChoice = (GenderBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        
        Gender gender = genderChoice switch
        {
            "Muski" => Gender.Male,
            "Zenski" => Gender.Female,
            "Drugo" => Gender.Other,
            _ => throw new ArgumentException("Invalid status")
        };
        
        var education = (EducationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        DateTime? birthDay = BirthDatePicker.SelectedDate?.DateTime;

        var nameError = ValidateField(name, "Ime");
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
            int penaltyPoints = 0;
            bool isBlocked = false;

            User user = new User(email, password, name, surname, birthDay.Value, gender, phone);
            Student student = new Student(education, penaltyPoints, isBlocked, user);
            _studentRepository.Create(student);
            LogInForm logInForm = new LogInForm();
            logInForm.Show();
            this.Close();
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