using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CreateTeacherWindow : Window
{
    private TeacherService _teacherService;
    private readonly TeacherFormViewModel _viewModel=new();

    public CreateTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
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
            Teacher teacher = new Teacher(
                NameBox.Text ?? "", 
                SurnameBox.Text ?? "", 
                gender,
                DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneBox.Text ?? "", 
                EmailBox.Text ?? "", 
                PasswordBox.Text ?? "", 
                LanguageBox.Text ?? "",
                LanguageLevelBox.Text ?? "", 
                DateTime.Now);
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
