using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Uix.Views;

public partial class ProfileWindow : Window
{
    private readonly long _userId;
    private readonly UserDbRepository _userRepository;
    private readonly StudentDbRepository _studentRepository;
    
    public ProfileWindow(long userId, UserDbRepository? userRepository = null, StudentDbRepository? studentRepository = null)
    {
        InitializeComponent();
        _userId = userId;
        _userRepository = userRepository ?? new UserDbRepository();
        _studentRepository = studentRepository ?? new StudentDbRepository();
        this.Opened += (_, _) => SetUpPage();
    }

    private void SetUpPage()
    {
        Student student = null;
        User user = null;
        try
        {
            student = _studentRepository.GetById(_userId);
            user = student.User;
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Null argument: {ex.ParamName}");
            LogInForm loginForm = new LogInForm();
            loginForm.Show();
            this.Close();
            return;
        }

        FirstNameBox.Text = user.Name;
        LastNameBox.Text = user.Surname;
        BirthDatePicker.SelectedDate = user.BirthDay;
        PhoneBox.Text = user.PhoneNumber;
        EmailBox.Text = user.EmailAddress;
        PasswordBox.Text = user.Password;

        string gender = user.Gender switch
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
            if (item.Content?.ToString() == student.EducationLevel)
            {
                EducationBox.SelectedItem = item;
                break;
            }
        }
    }

    private void SaveChangesButton_Click(object? sender, RoutedEventArgs e)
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

            User user = new User(_userId, email, password, name, surname, birthDay.Value, gender, phone);
            Student student = new Student(_userId, education, penaltyPoints, isBlocked, user);
            _studentRepository.Update(student);
            
            // refreshing this page after update
            ProfileWindow profileWindow = new ProfileWindow(_userId, _userRepository, _studentRepository);
            profileWindow.Show();
            Close();
        }
    }

    private void DeleteProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        _studentRepository.Delete(_userId);
        LogInForm loginForm = new LogInForm();
        loginForm.Show();
        Close();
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
}