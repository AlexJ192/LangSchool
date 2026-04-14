using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class UpdateTeacherWindow : Window
{
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private Teacher? _selectedTeacher;
    
    public UpdateTeacherWindow()
    {
        InitializeComponent(); 
        _teacherService = new TeacherService(new TeacherDbRepository()); 
        _teachers = new ObservableCollection<Teacher>(); 
        TeachersGrid.ItemsSource = _teachers; 
        TeacherHelper.LoadAllTeachers(_teachers);
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }
    
    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedTeacher = TeachersGrid.SelectedItem as Teacher;
        
        if (_selectedTeacher != null)
        {
            TeacherHelper.PopulateForm(_selectedTeacher, NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox, 
                PasswordBox, LanguageBox, LanguageLevelBox);
            
            UpdateButton.IsEnabled = true;
        }
        else
        {
            UpdateButton.IsEnabled = false;
        }
    }
    
    private void UpdateTeacher_Click(object? sender, RoutedEventArgs e){
        if (_selectedTeacher == null)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage,"Niste izabrali predavaca!", isError: true);
            return;
        }
        
        try
        {
            string email = string.IsNullOrWhiteSpace(EmailBox.Text) ? _selectedTeacher.EmailAddress : EmailBox.Text;
            Teacher teacher = new Teacher(_selectedTeacher.Id ,NameBox.Text, SurnameBox.Text, (Gender)GenderBox.SelectedIndex,
                DatePicker.SelectedDate?.DateTime ?? DateTime.Now, PhoneBox.Text, email, PasswordBox.Text, LanguageBox.Text,
                (LanguageLevel)LanguageLevelBox.SelectedIndex, _selectedTeacher.DateAdded);
            _teacherService.UpdateTeacher(teacher);
            
            TeacherHelper.ShowStatusMessage(StatusMessage,"Predavac je uspesno izmenjen!", isError: false);
            TeacherHelper.LoadAllTeachers(_teachers);
            
            TeacherHelper.CleanForm(NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox, 
                PasswordBox, LanguageBox, LanguageLevelBox);

            UpdateButton.IsEnabled = false;
            _selectedTeacher = null;
        }
        catch(Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Greska: " + ex.Message, isError: true);
        }
    }
    
    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
