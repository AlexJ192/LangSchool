using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class CreateTeacherHomeWindow : Window
{
    private TeacherService _teacherService;
    
    public CreateTeacherHomeWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
    }
    
    private void AddItem_Click(object? sender, RoutedEventArgs e){
        var teacher = new Teacher(NameBox.Text, SurnameBox.Text, (Gender)GenderBox.SelectedIndex, DatePicker.SelectedDate?.DateTime ?? DateTime.Now, 
            PhoneBox.Text, EmailBox.Text, PasswordBox.Text, LanguageBox.Text, (LanguageLevel)LanguageLevelBox.SelectedIndex, DateTime.Now);
        _teacherService.CreateTeacher(teacher);
        Close();
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
