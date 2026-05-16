using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class BlockedStudentsWindow : Window
{
    private readonly StudentService _studentService;
    private readonly StudentViewModel _viewModel;
    
    public BlockedStudentsWindow()
    {
        InitializeComponent();

        _studentService = new StudentService(new StudentDbRepository());
        _viewModel = new StudentViewModel(_studentService);
        DataContext = _viewModel;
        BlockedStudentsGrid.ItemsSource = _viewModel.Students;
        _viewModel.LoadBlockedStudents();
        BlockedStudentsGrid.SelectionChanged += BlockedStudentsGrid_SelectionChanged;
    }
    
    private void BlockedStudentsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedStudent = BlockedStudentsGrid.SelectedItem as Student;
        UnblockStudentButton.IsEnabled = _viewModel.SelectedStudent != null;
    }
    
    private void UnblockStudentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedStudent == null)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Niste izabrali studenta!", true);
            return;
        }

        try
        {
            _studentService.UnblockStudent(_viewModel.SelectedStudent.Id);
            UserViewModel.ShowStatusMessage(StatusMessage, "Student je odblokiran!", false);
            _viewModel.LoadBlockedStudents();
            BlockedStudentsGrid.ItemsSource = _viewModel.Students;
            UnblockStudentButton.IsEnabled = false;
            _viewModel.SelectedStudent = null;
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)=>Close();
}
