using Avalonia.Controls;
using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class TeacherFormViewModel : BaseViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public Gender Gender { get; set; } = Gender.Male;
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-30);
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string LanguageLevel { get; set; } = string.Empty;

    public void PopulateForm(Teacher teacher, TextBox nameBox, TextBox surnameBox, ComboBox genderBox, 
        DatePicker datePicker, TextBox phoneBox, TextBox emailBox, TextBox passwordBox, 
        TextBox languageBox, TextBox languageLevelBox)
    {
        nameBox.Text = teacher.Name;
        surnameBox.Text = teacher.Surname;
        genderBox.SelectedIndex = (int)teacher.Gender;
        datePicker.SelectedDate = teacher.DateOfBirth;
        phoneBox.Text = teacher.PhoneNumber;
        emailBox.Text = teacher.EmailAddress;
        passwordBox.Text = teacher.Password;
        languageBox.Text = teacher.Language;
        languageLevelBox.Text = teacher.LanguageLevel;
    }
    
    public void CleanForm(params Control[] controls)
    {
        foreach (var control in controls)
        {
            switch (control)
            {
                case TextBox textBox:
                    textBox.Text = string.Empty;
                    break;
                case ComboBox comboBox:
                    comboBox.SelectedIndex = -1;
                    break;
                case DatePicker datePicker:
                    datePicker.SelectedDate = null;
                    break;
            }
        }
    }
}