using System.Collections.ObjectModel;
using System.Runtime.InteropServices.JavaScript;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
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
        _teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
        _viewModel = new TeacherViewModel(_teacherService);
        DataContext = _viewModel;
        _viewModel.PaginationChanged += UpdatePageDisplay;
        TeachersGrid.ItemsSource = _viewModel.Teachers;
        UpdatePageDisplay();
        _viewModel.LoadAllTeachers();
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }
    private void SortByName_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByName();
    private void SortBySurname_Click(object? sender, RoutedEventArgs e) => _viewModel.SortBySurname();
    private void SortByGender_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByGender();
    private void SortByDateOfBirth_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByDate();
    private void SortByPhoneNumber_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByPhoneNumber();
    private void SortByEmail_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByEmailAddress();
    private void SortByLanguage_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByLanguageTeacher();
    private void SortByLevel_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByLanguageLevelTeacher();
    private void UpdatePageDisplay() => PageInfoTextBlock.Text = _viewModel.UpdatePageDisplay();
    private void FirstPage_Click(object? sender, RoutedEventArgs e) => _viewModel.FirstPage();
    private void LastPage_Click(object? sender, RoutedEventArgs e) => _viewModel.LastPage();
    private void PreviousPage_Click(object? sender, RoutedEventArgs e) => _viewModel.PreviousPage();
    private void NextPage_Click(object? sender, RoutedEventArgs e) => _viewModel.NextPage();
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
