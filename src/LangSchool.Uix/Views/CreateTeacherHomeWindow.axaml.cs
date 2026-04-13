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
        try
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                ShowStatusMessage("Ime je obavezno polje!", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(SurnameBox.Text))
            {
                ShowStatusMessage("Prezime je obavezno polje!", isError: true);
                return;
            }

            if (GenderBox.SelectedIndex == -1)
            {
                ShowStatusMessage("Izaberite pol!", isError: true);
                return;
            }

            if (!DatePicker.SelectedDate.HasValue)
            {
                ShowStatusMessage("Izaberite datum rodjenja!", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                ShowStatusMessage("Telefon je obavezno polje!", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                ShowStatusMessage("Email je obavezno polje!", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Text))
            {
                ShowStatusMessage("Lozinka je obavezno polje!", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(LanguageBox.Text))
            {
                ShowStatusMessage("Jezik je obavezno polje!", isError: true);
                return;
            }

            if (LanguageLevelBox.SelectedIndex == -1)
            {
                ShowStatusMessage("Izaberite nivo jezika!", isError: true);
                return;
            }

            Teacher teacher = new Teacher(NameBox.Text, SurnameBox.Text, (Gender)GenderBox.SelectedIndex,
                DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneBox.Text, EmailBox.Text, PasswordBox.Text, LanguageBox.Text,
                (LanguageLevel)LanguageLevelBox.SelectedIndex, DateTime.Now);
            _teacherService.CreateTeacher(teacher);
            ShowStatusMessage("Predavac je uspesno dodat!", isError: false);
            CleanForm();
        }
        catch(Exception ex)
        {
            ShowStatusMessage("Greska: " + ex.Message, isError: true);
        }
    }

    private void ShowStatusMessage(string message, bool isError = false)
    {
        StatusMessage.Text = message;
        StatusMessage.Foreground = isError ? new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Red) 
            : new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Green);
        StatusMessage.IsVisible = true;
    }

    private void CleanForm()
    {
        NameBox.Text =  string.Empty;
        SurnameBox.Text = string.Empty;
        GenderBox.SelectedIndex = -1;
        DatePicker.SelectedDate = null;
        PhoneBox.Text = string.Empty;
        EmailBox.Text = string.Empty;
        PasswordBox.Text = string.Empty;
        LanguageBox.Text = string.Empty;
        LanguageLevelBox.SelectedIndex = -1;
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
