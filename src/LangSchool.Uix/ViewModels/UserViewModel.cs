using Avalonia.Controls;
using Avalonia.Media;
using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class UserViewModel
{
    public static string GetGenderDisplay(Gender gender) => gender switch
    {
        Gender.Male => "Muški",
        Gender.Female => "Ženski",
        Gender.Other => "Ostalo",
        _ => throw new ArgumentOutOfRangeException(nameof(gender))
    };

    public static Gender GetGenderFromDisplay(ComboBox comboBox)
    {
        var selectedItem = comboBox.SelectedItem as ComboBoxItem;
        return selectedItem?.Content?.ToString() switch
        {
            "Muški" => Gender.Male,
            "Ženski" => Gender.Female,
            "Ostalo" => Gender.Other,
            _ => throw new ArgumentOutOfRangeException(nameof(comboBox))
        };
    }

    public static void ShowStatusMessage(TextBlock statusText, string message, bool isError = false)
    {
        statusText.Text = message;
        statusText.Foreground = isError ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.Green);
        statusText.IsVisible = true;
    }
    
    
    public static void CleanForm(params Control[] controls)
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
    
    public static void PopulateForm(Teacher teacher, TextBox nameBox, TextBox surnameBox, ComboBox genderBox, 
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
}