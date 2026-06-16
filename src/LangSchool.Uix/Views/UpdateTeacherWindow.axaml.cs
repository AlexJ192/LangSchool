using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class UpdateTeacherWindow : Window
{
    private readonly TeacherViewModel _viewModel;
    private TeacherService _teacherService;
    private Teacher? _selectedTeacher;

    public UpdateTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
        _viewModel = new TeacherViewModel(_teacherService);
        DataContext = _viewModel;
        TeachersGrid.ItemsSource = _viewModel.Teachers;
        _viewModel.LoadAllTeachers();
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }

    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedTeacher = TeachersGrid.SelectedItem as Teacher;

        if (_selectedTeacher != null)
        {
            UserViewModel.PopulateForm(_selectedTeacher, NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox, PasswordBox, LanguageBox, LanguageLevelBox);
            UpdateButton.IsEnabled = true;
        }
        else
        {
            UpdateButton.IsEnabled = false;
        }
    }

    private void UpdateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedTeacher == null)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Niste izabrali predavača!", isError: true);
            return;
        }

        try
        {
            string email = string.IsNullOrWhiteSpace(EmailBox.Text) ? _selectedTeacher.EmailAddress : EmailBox.Text;
            TeacherInputDto inputDto = new TeacherInputDto
            {
                Id = _selectedTeacher.Id,
                Name = NameBox.Text ?? "",
                Surname = SurnameBox.Text ?? "",
                Gender = UserViewModel.GetGenderFromDisplay(GenderBox),
                DateOfBirth = DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneNumber = PhoneBox.Text ?? "",
                EmailAddress = email,
                Password = PasswordBox.Text ?? "",
                Language = LanguageBox.Text ?? "",
                LanguageLevel = LanguageLevelBox.Text ?? "",
                DateAdded = _selectedTeacher.DateAdded
            };
            _teacherService.UpdateTeacher(inputDto);

            UserViewModel.ShowStatusMessage(StatusMessage, "Predavač je uspesno izmenjen!", isError: false);
            _viewModel.LoadAllTeachers();

            UserViewModel.CleanForm(NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox,
                PasswordBox, LanguageBox, LanguageLevelBox);

            UpdateButton.IsEnabled = false;
            _selectedTeacher = null;
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
