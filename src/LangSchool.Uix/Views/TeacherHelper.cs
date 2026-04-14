using Avalonia.Controls;
using Avalonia.Media;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;
using System.Collections.ObjectModel;

namespace LangSchool.Uix.Views;

public static class TeacherHelper
{
    private static TeacherService? _teacherService;
    
    private static TeacherService GetTeacherService()
    {
        _teacherService ??= new TeacherService(new TeacherDbRepository());
        return _teacherService;
    }
    
    public static void LoadAllTeachers(ObservableCollection<Teacher> teachers)
    {
        List<Teacher> allTeachers = GetTeacherService().GetAllTeachers(); 
        teachers.Clear();
        foreach(Teacher teacher in allTeachers) 
            teachers.Add(teacher);
    }
    
    public static void ShowStatusMessage(TextBlock statusText, string message, bool isError = false)
    {
        statusText.Text = message;
        statusText.Foreground = isError ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.Green);
        statusText.IsVisible = true;
    }
    
    public static void CleanForm(TextBox nameBox, TextBox surnameBox, ComboBox genderBox, 
        DatePicker datePicker, TextBox phoneBox, TextBox emailBox, TextBox passwordBox, 
        TextBox languageBox, ComboBox languageLevelBox)
    {
        nameBox.Text = string.Empty;
        surnameBox.Text = string.Empty;
        genderBox.SelectedIndex = -1;
        datePicker.SelectedDate = null;
        phoneBox.Text = string.Empty;
        emailBox.Text = string.Empty;
        passwordBox.Text = string.Empty;
        languageBox.Text = string.Empty;
        languageLevelBox.SelectedIndex = -1;
    }
    
    public static void PopulateForm(Teacher teacher, TextBox nameBox, TextBox surnameBox, ComboBox genderBox, DatePicker datePicker, TextBox phoneBox, 
        TextBox emailBox, TextBox passwordBox, TextBox languageBox, ComboBox languageLevelBox)
    {
        nameBox.Text = teacher.Name;
        surnameBox.Text = teacher.Surname;
        genderBox.SelectedIndex = (int)teacher.Gender;
        datePicker.SelectedDate = teacher.DateOfBirth;
        phoneBox.Text = teacher.PhoneNumber;
        emailBox.Text = teacher.EmailAddress;
        passwordBox.Text = teacher.Password;
        languageBox.Text = teacher.Language;
        
        string level = teacher.LanguageLevel.ToString();
        for (int i = 0; i < languageLevelBox.Items.Count; i++)
        {
            if (languageLevelBox.Items[i] is ComboBoxItem item && item.Content?.ToString() == level)
            {
                languageLevelBox.SelectedIndex = i;
                break;
            }
        }
    }
    
    public static Gender GetGenderFromComboBox(ComboBox genderBox)
    {
        return genderBox.SelectedIndex switch
        {
            0 => Gender.Male,
            1 => Gender.Female,
            _ => Gender.Other
        };
    }
    
    public static LanguageLevel GetLanguageLevelFromComboBox(ComboBox languageLevelBox)
    {
        return languageLevelBox.SelectedIndex switch
        {
            0 => LanguageLevel.A1,
            1 => LanguageLevel.A2,
            2 => LanguageLevel.B1,
            3 => LanguageLevel.B2,
            4 => LanguageLevel.C1,
            5 => LanguageLevel.C2,
            _ => LanguageLevel.A1
        };
    }
}