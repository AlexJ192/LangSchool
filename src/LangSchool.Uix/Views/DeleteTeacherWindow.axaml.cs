using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class DeleteTeacherWindow : Window
{
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private Teacher? _selectedTeacher;
    
    public DeleteTeacherWindow()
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
            DeleteButton.IsEnabled = true;
        }
        else
        {
            DeleteButton.IsEnabled = false;
        }
    }

    private void DeleteTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedTeacher == null)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, "Niste izabrali predavača!", isError: true);
            return;
        }
        try
        {
            _teacherService.DeleteTeacher(_selectedTeacher);
            TeacherHelper.ShowStatusMessage(StatusMessage, "Predavač je uspešno obrisan!", isError: false);
            TeacherHelper.LoadAllTeachers(_teachers);

            DeleteButton.IsEnabled = false;
            _selectedTeacher = null;
        }
        catch(Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
