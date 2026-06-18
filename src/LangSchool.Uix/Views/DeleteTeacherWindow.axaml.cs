using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class DeleteTeacherWindow : Window
{
    private TeacherService _teacherService;
    private readonly TeacherViewModel _viewModel;

    public DeleteTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
        _viewModel = new TeacherViewModel(_teacherService);
        DataContext = _viewModel;
        TeachersGrid.ItemsSource = _viewModel.Teachers;
        _viewModel.LoadAllTeachers();
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }

    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedTeacher = TeachersGrid.SelectedItem as Teacher;
        DeleteButton.IsEnabled = _viewModel.SelectedTeacher != null;
    }

    private void DeleteTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedTeacher == null)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Niste izabrali predavača!", isError: true);
            return;
        }
        try
        {
            if (_viewModel.SelectedTeacher is null)
            {
                UserViewModel.ShowStatusMessage(StatusMessage, "Niste izabrali predavača!", isError: true);
                return;
            }
            _teacherService.DeleteTeacher(_viewModel.SelectedTeacher?.Id ?? throw new Exception("Predavač nije pronađen."));
            UserViewModel.ShowStatusMessage(StatusMessage, "Predavač je uspešno obrisan!", isError: false);
            _viewModel.LoadAllTeachers();
            DeleteButton.IsEnabled = false;
            _viewModel.SelectedTeacher = null;
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();

}
