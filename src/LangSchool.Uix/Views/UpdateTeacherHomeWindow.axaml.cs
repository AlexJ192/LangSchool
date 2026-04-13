using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class UpdateTeacherHomeWindow : Window
{
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private Teacher? _selectedTeacher;
    
    public UpdateTeacherHomeWindow()
    {
        InitializeComponent(); 
        _teacherService = new TeacherService(new TeacherDbRepository()); 
        _teachers = new ObservableCollection<Teacher>(); 
        TeachersGrid.ItemsSource = _teachers; 
        LoadAllTeachers();
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }

    private void LoadAllTeachers()
    {
        List<Teacher> teachers = _teacherService.GetAllTeachers(); 
        _teachers.Clear();
        foreach(Teacher teacher in teachers) 
            _teachers.Add(teacher);
    }
    
    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedTeacher = TeachersGrid.SelectedItem as Teacher;
        
        if (_selectedTeacher != null)
        {
            NameBox.Text = _selectedTeacher.Name;
            SurnameBox.Text = _selectedTeacher.Surname;
            GenderBox.SelectedIndex = (int)_selectedTeacher.Gender;
            DatePicker.SelectedDate = _selectedTeacher.DateOfBirth;
            PhoneBox.Text = _selectedTeacher.PhoneNumber;
            EmailBox.Text = _selectedTeacher.EmailAddress;
            PasswordBox.Text = _selectedTeacher.Password;
            LanguageBox.Text = _selectedTeacher.Language;
            
            string level = _selectedTeacher.LanguageLevel.ToString();
            for (int i = 0; i < LanguageLevelBox.Items.Count; i++)
            {
                ComboBoxItem? item = LanguageLevelBox.Items[i] as ComboBoxItem;
                if (item != null && item.Content.ToString() == level)
                {
                    LanguageLevelBox.SelectedIndex = i;
                    break;
                }
            }
            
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
            ShowStatusMessage("Niste izabrali predavaca!", isError: true);
            return;
        }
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

            string email = string.IsNullOrWhiteSpace(EmailBox.Text) ? _selectedTeacher.EmailAddress : EmailBox.Text;
            Teacher teacher = new Teacher(_selectedTeacher.Id ,NameBox.Text, SurnameBox.Text, (Gender)GenderBox.SelectedIndex,
                DatePicker.SelectedDate?.DateTime ?? DateTime.Now, PhoneBox.Text, email, PasswordBox.Text, LanguageBox.Text,
                (LanguageLevel)LanguageLevelBox.SelectedIndex, _selectedTeacher.DateAdded);
            _teacherService.UpdateTeacher(teacher);
            
            ShowStatusMessage("Predavac je uspesno izmenjen!", isError: false);
            LoadAllTeachers();
            CleanForm();

            UpdateButton.IsEnabled = false;
            _selectedTeacher = null;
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
