using System.Collections.ObjectModel;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.Views;

namespace LangSchool.Uix.ViewModels;

public class TeacherViewModel :BaseViewModel
{
    private static TeacherService? _teacherService;
    public ObservableCollection<Teacher> Teachers { get; } = new();
    private Teacher? _selectedTeacher;
    public Teacher? SelectedTeacher
    {
        get => _selectedTeacher;
        set
        {
            _selectedTeacher = value;
        }
    }
    public string LanguageFilter { get; set; } = string.Empty;
    public string LevelFilter { get; set; } = string.Empty;
    public DateTime? StartDateFilter { get; set; }
    public DateTime? EndDateFilter { get; set; }
    public string StatusMessage { get; private set; } = string.Empty;
    public bool HasError => StatusMessage.StartsWith("Greška");
    
    public TeacherViewModel(TeacherService teacherService)
    {
        _teacherService = teacherService;
    }
    public void LoadAllTeachers()
    {
        var allTeachers = _teacherService.GetAllTeachers();
        Teachers.Clear();
        foreach (var teacher in allTeachers)
        {
            Teachers.Add(teacher);
        }
    }
   
    public void SearchTeachers()
    {
        var allTeachers = _teacherService.GetAllTeachers();
        var filtered = allTeachers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(LanguageFilter)) filtered = filtered.Where(t => t.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
        
        if (!string.IsNullOrWhiteSpace(LevelFilter)) filtered = filtered.Where(t => t.LanguageLevel.Contains(LevelFilter, StringComparison.OrdinalIgnoreCase));
        if (StartDateFilter.HasValue) filtered = filtered.Where(t => t.DateAdded >= StartDateFilter.Value);
        
        if (EndDateFilter.HasValue) filtered = filtered.Where(t => t.DateAdded <= EndDateFilter.Value);
    
        Teachers.Clear();
        foreach (var teacher in filtered)
        {
            Teachers.Add(teacher);
        }
    
        StatusMessage = Teachers.Count == 0 ? "Nema predavača koji odgovaraju kriterijumima." : string.Empty;
    }
    
    public void ClearFilters()
    {
        LanguageFilter = string.Empty;
        LevelFilter = string.Empty;
        StartDateFilter = null;
        EndDateFilter = null;
        LoadAllTeachers();
        StatusMessage = string.Empty;
    }
  
}
