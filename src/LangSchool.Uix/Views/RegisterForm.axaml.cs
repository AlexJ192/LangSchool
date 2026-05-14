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
    
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => NavigateToLogin();

    private void NavigateToLogin()
    {
        new LogInForm().Show();
        Close();
    }
    
   
}