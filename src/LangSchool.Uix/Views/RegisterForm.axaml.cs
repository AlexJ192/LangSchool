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
    private readonly RegisterViewModel _viewModel;

    public RegisterForm()
    {
        InitializeComponent();
        _viewModel = new RegisterViewModel(Injector.CreateInstance<StudentService>());
        DataContext = _viewModel;
        FirstNameBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(RegisterViewModel.Name)) { Source = _viewModel });
        LastNameBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(RegisterViewModel.Surname)) { Source = _viewModel });
        PhoneBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(RegisterViewModel.PhoneNumber)) { Source = _viewModel });
        EmailBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(RegisterViewModel.Email)) { Source = _viewModel });
        PasswordBox.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(RegisterViewModel.Password)) { Source = _viewModel });
        
    }
    

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Name = FirstNameBox.Text ?? "";
        _viewModel.Surname = LastNameBox.Text ?? "";
        _viewModel.Gender = UserViewModel.GetGenderFromDisplay(GenderBox);
        _viewModel.DateOfBirth = BirthDatePicker.SelectedDate?.DateTime ?? DateTime.Today.AddYears(-20);
        _viewModel.PhoneNumber = PhoneBox.Text ?? "";
        _viewModel.Email = EmailBox.Text ?? "";
        _viewModel.Password = PasswordBox.Text ?? "";
        _viewModel.EducationLevel = GetEducationLevel();
        
        if (_viewModel.Register())
        {
            NavigateToLogin();
        }
        else
        {
            UserViewModel.ShowStatusMessage(StatusMessage, _viewModel.ErrorMessage, isError: true);
        }
    }

    private EducationLevel GetEducationLevel()
    {
        if (EducationBox.SelectedItem is ComboBoxItem selected)
        {
            return EducationLevelViewModel.ToEnum(selected.Content?.ToString());
        }
        return EducationLevel.HighSchool;
    }
    
    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
    private void BackToLogin_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();
   
}