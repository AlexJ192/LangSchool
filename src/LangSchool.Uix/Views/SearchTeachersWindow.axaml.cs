using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class SearchTeachersWindow : Window
{
    private readonly TeacherViewModel _viewModel;
    private TeacherService _teacherService;
    public SearchTeachersWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository());
        _viewModel = new TeacherViewModel(_teacherService);
        DataContext = _viewModel;
        _viewModel.PaginationChanged += UpdatePageDisplay;
        TeachersGrid.ItemsSource = _viewModel.Teachers;
        UpdatePageDisplay();
        _viewModel.LoadAllTeachers();
    }
     private void UpdatePageDisplay() {
           PageInfoTextBlock.Text = $"{_viewModel.Pagination.CurrentPage} / {_viewModel.Pagination.TotalPages}";
     }
     private void FirstPage_Click(object? sender, RoutedEventArgs e) {
         _viewModel.Pagination.FirstPage();
         UpdatePageDisplay();
     }
     private void LastPage_Click(object? sender, RoutedEventArgs e) {
         _viewModel.Pagination.LastPage();
         UpdatePageDisplay();
     }
     private void SortByName_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByName();
         UpdatePageDisplay();
     }
     private void SortBySurname_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortBySurname();
         UpdatePageDisplay();
     }
     private void SortByGender_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByGender();
         UpdatePageDisplay();
     }
     private void SortByDateOfBirth_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByDate();
         UpdatePageDisplay();
     }
     private void SortByPhone_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByPhoneNumber();
         UpdatePageDisplay();
     }
     private void SortByEmail_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByEmailAddress();
         UpdatePageDisplay();
     }
     private void SortByLanguage_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByLanguageTeacher();
         UpdatePageDisplay();
     }
     private void SortByLevel_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByLanguageLevelTeacher();
         UpdatePageDisplay();
     }
     private void SortByDateAdded_Click(object? sender, RoutedEventArgs e) {
         _viewModel.SortByDateAdded();
         UpdatePageDisplay();
     }
     private void PreviousPage_Click(object? sender, RoutedEventArgs e) {
         _viewModel.Pagination.PreviousPage();
         UpdatePageDisplay();
     }
     private void NextPage_Click(object? sender, RoutedEventArgs e) {
         _viewModel.Pagination.NextPage();
         UpdatePageDisplay();
     }
    private void SearchButton_Click(object? sender, RoutedEventArgs e) {
        try {
            _viewModel.LanguageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? "" : LanguageFilterBox.Text.Trim();
            _viewModel.LevelFilter = string.IsNullOrWhiteSpace(LevelFilterBox.Text) ? "" : LevelFilterBox.Text.Trim();
            _viewModel.StartDateFilter = DateFromPicker.SelectedDate?.DateTime;
            _viewModel.EndDateFilter = DateToPicker.SelectedDate?.DateTime;
            _viewModel.SearchTeachers();
            UpdatePageDisplay();
            
            if (_viewModel.Teachers.Count == 0) {
                UserViewModel.ShowStatusMessage(StatusMessage, "Ne postoji predavač koji odgovara kriterijumima", false);
            }
            else {
                StatusMessage.IsVisible = false;
            }
        }
        catch (Exception ex) {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = "";
        LevelFilterBox.Text = "";
        DateFromPicker.SelectedDate = null;
        DateToPicker.SelectedDate = null;
        _viewModel.ClearFilters();
        UpdatePageDisplay();
        StatusMessage.IsVisible = false;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}