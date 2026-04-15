using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class CreateTeacherWindow : Window
{
    private TeacherService _teacherService;

    public CreateTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
    }

    private void CreateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Teacher teacher = new Teacher(NameBox.Text, SurnameBox.Text, TeacherHelper.GetGenderFromComboBox(GenderBox),
                DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneBox.Text, EmailBox.Text, PasswordBox.Text, LanguageBox.Text,
                TeacherHelper.GetLanguageLevelFromComboBox(LanguageLevelBox), DateTime.Now);
            _teacherService.CreateTeacher(teacher);
            TeacherHelper.ShowStatusMessage(StatusMessage, "Predavač je uspešno dodat!", isError: false);
            TeacherHelper.CleanForm(NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox,
                PasswordBox, LanguageBox, LanguageLevelBox);
        }
        catch (Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
