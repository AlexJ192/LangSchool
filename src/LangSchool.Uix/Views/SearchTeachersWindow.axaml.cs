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
            string? languageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? null : LanguageFilterBox.Text.Trim();
            string? languageLevelFilter = string.IsNullOrWhiteSpace(LevelFilterBox.Text) ? null : LevelFilterBox.Text.Trim();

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
        LevelFilterBox.Text = "";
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