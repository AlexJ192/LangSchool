using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class DeleteTeacherHomeWindow : Window
{
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private Teacher? _selectedTeacher;
    
    public DeleteTeacherHomeWindow()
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
            DeleteButton.IsEnabled = true;
        }
        else
        {
            DeleteButton.IsEnabled = false;
        }
    }
    
    private void DeleteTeacher_Click(object? sender, RoutedEventArgs e){
        if (_selectedTeacher == null)
        {
            ShowStatusMessage("Niste izabrali predavaca!", isError: true);
            return;
        }
        try
        {
            _teacherService.DeleteTeacher(_selectedTeacher);
            ShowStatusMessage("Predavac je uspesno obrisan!", isError: false);
            LoadAllTeachers();

            DeleteButton.IsEnabled = false;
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
    
    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
