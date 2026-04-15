using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Service;

namespace LangSchool.Uix.Views;

public partial class SearchTeachersWindow : Window
{
    private TeacherService _teacherService;
    private ObservableCollection<Teacher> _teachers;
    private List<Teacher> _allTeachers;

    public SearchTeachersWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository());
        _teachers = new ObservableCollection<Teacher>();
        _allTeachers = new List<Teacher>();
        _allTeachers = _teacherService.GetAllTeachers();

        TeachersGrid.ItemsSource = _teachers;

        TeacherHelper.LoadAllTeachers(_teachers);
    }

    public static List<Teacher> FilterTeachers(List<Teacher> allTeachers, string? language, LanguageLevel? level, DateOnly? dateFrom, DateOnly? dateTo)
    {
        IEnumerable<Teacher> filtered = allTeachers.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(language))
        {
            filtered = filtered.Where(t => t.Language.Contains(language, StringComparison.OrdinalIgnoreCase));
        }

        if (level.HasValue)
        {
            filtered = filtered.Where(t => t.LanguageLevel == level.Value);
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
            string? languageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? null : LanguageFilterBox.Text.Trim();

            LanguageLevel? languageLevelFilter = null;
            if (LevelFilterBox.SelectedItem is ComboBoxItem selectedLevel && selectedLevel.Content != null)
            {
                string levelValue = selectedLevel.Content.ToString()!;
                if (!string.IsNullOrEmpty(levelValue))
                {
                    languageLevelFilter = Enum.Parse<LanguageLevel>(levelValue);
                }
            }

            DateOnly? dateFromFilter = DateFromPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(DateFromPicker.SelectedDate.Value.DateTime) : null;
            DateOnly? dateToFilter = DateToPicker.SelectedDate.HasValue ? DateOnly.FromDateTime(DateToPicker.SelectedDate.Value.DateTime) : null;

            List<Teacher> filtered = FilterTeachers(_allTeachers, languageFilter, languageLevelFilter, dateFromFilter, dateToFilter);

            _teachers.Clear();
            foreach (Teacher teacher in filtered)
                _teachers.Add(teacher);

            if (_teachers.Count == 0)
                TeacherHelper.ShowStatusMessage(StatusMessage, "Ne postoji predavač koji odgovara kriterijumima", false);
            else
                StatusMessage.IsVisible = false;

        }
        catch (Exception ex)
        {
            TeacherHelper.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = "";
        LevelFilterBox.SelectedItem = null;
        DateFromPicker.SelectedDate = null;
        DateToPicker.SelectedDate = null;
        TeacherHelper.LoadAllTeachers(_teachers);
        StatusMessage.IsVisible = false;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}