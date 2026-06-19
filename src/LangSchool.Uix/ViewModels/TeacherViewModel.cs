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
    private List<Teacher> _allTeachers = new();
    private List<Teacher> _filteredTeachers = new();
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
    public PaginationViewModel Pagination { get; } = new();
    public SortingViewModel Sorting { get; } = new();
    public TeacherViewModel(TeacherService teacherService)
    {
        _teacherService = teacherService;
        Pagination.PageChanged += () => ApplyDisplay();
        Sorting.SortChanged += () => ApplyDisplay();
        Pagination.ItemsPerPage = 8;
    }
    public void LoadAllTeachers()
    {
        var allTeachers = _teacherService.GetAllTeachers();
        _allTeachers = new List<Teacher>(allTeachers);
        _filteredTeachers = new List<Teacher>(_allTeachers);
        Pagination.TotalItems = _filteredTeachers.Count;
        Pagination.CurrentPage = 1;
        ApplyDisplay();
    }
   
    public void SearchTeachers()
    {
        var allTeachers = _teacherService.GetAllTeachers();
        var filtered = allTeachers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(LanguageFilter)) filtered = filtered.Where(t => t.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
        
        if (!string.IsNullOrWhiteSpace(LevelFilter)) filtered = filtered.Where(t => t.LanguageLevel.Contains(LevelFilter, StringComparison.OrdinalIgnoreCase));
        if (StartDateFilter.HasValue) filtered = filtered.Where(t => t.DateAdded >= StartDateFilter.Value);
        
        if (EndDateFilter.HasValue) filtered = filtered.Where(t => t.DateAdded <= EndDateFilter.Value);
        
        _filteredTeachers = filtered.ToList();
        Pagination.TotalItems = _filteredTeachers.Count;
        Pagination.CurrentPage = 1;
        ApplyDisplay();
    
        StatusMessage = Teachers.Count == 0 ? "Nema predavača koji odgovaraju kriterijumima." : string.Empty;
    }
    public event Action? PaginationChanged;
    public void Refresh() => LoadAllTeachers();
    public void SortByName() => Sorting.SortBy(TeacherSortField.Name);
    public void SortBySurname() => Sorting.SortBy(TeacherSortField.Surname);
    public void SortByGender() => Sorting.SortBy(TeacherSortField.Gender);
    public void SortByDate() => Sorting.SortBy(TeacherSortField.DateOfBirth);
    public void SortByPhoneNumber() => Sorting.SortBy(TeacherSortField.PhoneNumber);
    public void SortByEmailAddress() => Sorting.SortBy(TeacherSortField.EmailAddress);
    public void SortByPassword() => Sorting.SortBy(TeacherSortField.Password);
    public void SortByLanguageTeacher() => Sorting.SortBy(TeacherSortField.Language);
    public void SortByLanguageLevelTeacher() => Sorting.SortBy(TeacherSortField.LanguageLevel);
    public void SortByDateAdded() => Sorting.SortBy(TeacherSortField.DateAdded);
    private void ApplyDisplay()
    {
        IEnumerable<Teacher> sortedTeachers = _filteredTeachers;
        if (Sorting.CurrentSortTeacher != null) {
            sortedTeachers = Sorting.CurrentSortTeacher.Direction == SortDirection.Ascending ? _filteredTeachers.OrderBy(GetKeySelector(Sorting.CurrentSortTeacher.Field)) : _filteredTeachers.OrderByDescending(GetKeySelector(Sorting.CurrentSortTeacher.Field));
        }
        var pagedTeachers = Pagination.Apply(sortedTeachers);
    
        Teachers.Clear();
        foreach (var teacher in pagedTeachers)
        {
            Teachers.Add(teacher);
        }
        PaginationChanged?.Invoke();
    }
    private Func<Teacher, object> GetKeySelector(TeacherSortField field)
    {
        return field switch
        {
            TeacherSortField.Name => t => t.Name,
            TeacherSortField.Surname => t => t.Surname,
            TeacherSortField.Gender => t => t.Gender,
            TeacherSortField.DateOfBirth => t => t.DateOfBirth,
            TeacherSortField.PhoneNumber => t => t.PhoneNumber,
            TeacherSortField.EmailAddress => t => t.EmailAddress,
            TeacherSortField.Password => t => t.Password,
            TeacherSortField.Language => t => t.Language,
            TeacherSortField.LanguageLevel => t => t.LanguageLevel,
            TeacherSortField.DateAdded => t => t.DateAdded
        };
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
    public string UpdatePageDisplay() {
         return $"{Pagination.CurrentPage} / {Pagination.TotalPages}";
    }
    public void FirstPage() {
        Pagination.FirstPage();
        ApplyDisplay();
        UpdatePageDisplay();
    }
    public void LastPage() {
        Pagination.LastPage();
        ApplyDisplay();
        UpdatePageDisplay();
    }
    public void PreviousPage() {
        Pagination.PreviousPage();
        ApplyDisplay();
        UpdatePageDisplay();
    }
    public void NextPage() {
        Pagination.NextPage();
        ApplyDisplay();
        UpdatePageDisplay();
    }
}
