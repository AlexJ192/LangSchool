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
        _viewModel = new RegisterViewModel(new StudentService());
        DataContext = _viewModel;
    }

    private void CancleButton_Click(object? sender, RoutedEventArgs e)
    {
        LogInForm logInForm = new LogInForm();
        logInForm.Show();
        this.Close();
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.Name = FirstNameBox.Text ?? "";
        _viewModel.Surname = LastNameBox.Text ?? "";
        _viewModel.Gender = GetGender();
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
            ShowError(_viewModel.ErrorMessage);
        }
    }
    private Gender GetGender()
    {
        if (GenderBox.SelectedItem is ComboBoxItem selected)
        {
            return selected.Content?.ToString() switch
            {
                "Muski" => Gender.Male,
                "Zenski" => Gender.Female,
                "Ostalo" => Gender.Other,
                _ => Gender.Male
            };
        }
        return Gender.Male;
    }

    private EducationLevel GetEducationLevel()
    {
        if (EducationBox.SelectedItem is ComboBoxItem selected)
        {
            return EducationLevelViewModel.ToEnum(selected.Content?.ToString());
        }
        return EducationLevel.HighSchool;
    }
    
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();

    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
    
    private void ShowError(string message)
    {
        StatusMessage.Text = message;
        StatusMessage.IsVisible = true;
    }
}