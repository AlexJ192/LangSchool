using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class SearchTeachersWindow : Window
{
    private readonly TeacherViewModel _viewModel;
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private List<Teacher> _allTeachers;

    public SearchTeachersWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
        _viewModel = new TeacherViewModel(_teacherService);
        _teachers = new ObservableCollection<Teacher>();
        _allTeachers = new List<Teacher>();
        _allTeachers = _teacherService.GetAllTeachers();

        TeachersGrid.ItemsSource = _viewModel.Teachers;

        _viewModel.LoadAllTeachers();
    }

    public static List<Teacher> FilterTeachers(List<Teacher> allTeachers, string? language, string? languageLevel, DateOnly? dateFrom, DateOnly? dateTo)
    {
        IEnumerable<Teacher> filtered = allTeachers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(language) && !string.IsNullOrWhiteSpace(languageLevel))
        {
            string searchLanguage = language.Trim().ToLower();
            string searchLevel = languageLevel.Trim().ToUpper();

            filtered = filtered.Where(teacher =>
            {
                string[] teacherLanguages = teacher.Language.Split(',');
                string[] teacherLevels = teacher.LanguageLevel.Split(',');

                for (int i = 0; i < teacherLanguages.Length && i < teacherLevels.Length; i++)
                {
                    if (teacherLanguages[i].Trim().ToLower().Contains(searchLanguage) &&
                        teacherLevels[i].Trim().ToUpper().Contains(searchLevel))
                    {
                        return true;
                    }
                }
                return false;
            });
        }
        if (!string.IsNullOrWhiteSpace(language))
        {
            string searchText = language.Trim().ToLower();
            filtered = filtered.Where(teacher => teacher.Language.ToLower().Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(languageLevel))
        {
            string searchLevels = languageLevel.Trim().ToUpper();
            filtered = filtered.Where(teacher => teacher.LanguageLevel.ToUpper().Contains(searchLevels));
        }

        if (dateFrom.HasValue && dateTo.HasValue)
        {
            filtered = filtered.Where(t =>
                DateOnly.FromDateTime(t.DateAdded) >= dateFrom.Value &&
                DateOnly.FromDateTime(t.DateAdded) <= dateTo.Value);
        }
        else if (dateFrom.HasValue && !dateTo.HasValue)
        {
            filtered = filtered.Where(t => DateOnly.FromDateTime(t.DateAdded) >= dateFrom.Value);
        }
        else if (!dateFrom.HasValue && dateTo.HasValue)
        {
            filtered = filtered.Where(t => DateOnly.FromDateTime(t.DateAdded) <= dateTo.Value);
        }

        return filtered.ToList();
    }

    private void SearchButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            _viewModel.LanguageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? "" : LanguageFilterBox.Text.Trim();
            
            _viewModel.LevelFilter = string.IsNullOrWhiteSpace(LevelFilterBox.Text) ? "" : LevelFilterBox.Text.Trim();
            
            _viewModel.StartDateFilter = DateFromPicker.SelectedDate?.DateTime;
            _viewModel.EndDateFilter = DateToPicker.SelectedDate?.DateTime;
       
            _viewModel.SearchTeachers();
            
            if (_viewModel.Teachers.Count == 0)
            {
                UserViewModel.ShowStatusMessage(StatusMessage, "Ne postoji predavač koji odgovara kriterijumima", false);
            }
            else
            {
                StatusMessage.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = "";
        LevelFilterBox.Text = "";
        DateFromPicker.SelectedDate = null;
        DateToPicker.SelectedDate = null;
        _viewModel.LoadAllTeachers();
        StatusMessage.IsVisible = false;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}