using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CreateTeacherWindow : Window
{
    private TeacherService _teacherService;
    private readonly TeacherFormViewModel _viewModel = new();

    public CreateTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
        GenderBox.SelectedIndex = 0;
    }

    private void CreateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (GenderBox.SelectedItem == null)
            {
                UserViewModel.ShowStatusMessage(StatusMessage, "Izaberite pol.", isError: true);
                return;
            }

            Gender gender = UserViewModel.GetGenderFromDisplay(GenderBox);
            TeacherInputDto inputDto = new TeacherInputDto
            {
                Name = NameBox.Text ?? "",
                Surname = SurnameBox.Text ?? "",
                Gender = gender,
                DateOfBirth = DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneNumber = PhoneBox.Text ?? "",
                EmailAddress = EmailBox.Text ?? "",
                Password = PasswordBox.Text ?? "",
                Language = LanguageBox.Text ?? "",
                LanguageLevel = LanguageLevelBox.Text ?? "",
                DateAdded = DateTime.Now
            };
            _teacherService.CreateTeacher(inputDto);
            Teacher teacher = new Teacher(NameBox.Text ?? "", SurnameBox.Text ?? "", gender,DatePicker.SelectedDate?.DateTime ?? DateTime.Now, PhoneBox.Text ?? "", EmailBox.Text ?? "", PasswordBox.Text ?? "", LanguageBox.Text ?? "",LanguageLevelBox.Text ?? "", DateTime.Now);
            _teacherService.CreateTeacher(teacher);
            UserViewModel.ShowStatusMessage(StatusMessage, "Predavač  je uspešno dodat!", isError: false);
            _viewModel.CleanForm(NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox, PasswordBox, LanguageBox, LanguageLevelBox);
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
