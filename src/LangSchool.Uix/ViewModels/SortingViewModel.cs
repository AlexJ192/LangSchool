using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class SortingViewModel : BaseViewModel {
    private TeacherSorting? _currentTeacherSort;
    public TeacherSorting? CurrentSort => _currentTeacherSort;
    public SortDirection CurrentSortDirection => _currentTeacherSort?.Direction ?? SortDirection.Ascending;
    public string SortDirectionIcon => CurrentSortDirection == SortDirection.Ascending ? "^" : "v";
    public bool IsSortedByName => _currentTeacherSort?.Field == TeacherSortField.Name;
    public bool IsSortedBySurname => _currentTeacherSort?.Field == TeacherSortField.Surname;
    public bool IsSortedByGender => _currentTeacherSort?.Field == TeacherSortField.Gender;
    public bool IsSortedByDate => _currentTeacherSort?.Field == TeacherSortField.DateOfBirth;
    public bool IsSortedByPhoneNumber => _currentTeacherSort?.Field == TeacherSortField.PhoneNumber;
    public bool IsSortedByEmailAddress => _currentTeacherSort?.Field == TeacherSortField.EmailAddress;
    public bool IsSortedByPassword => _currentTeacherSort?.Field == TeacherSortField.Password;
    public bool IsSortedByLanguageTeacher => _currentTeacherSort?.Field == TeacherSortField.Language;
    public bool IsSortedByLanguageLevelTeacher => _currentTeacherSort?.Field == TeacherSortField.LanguageLevel;
    public bool IsSortedByDateAdded => _currentTeacherSort?.Field == TeacherSortField.DateAdded;
    public event Action? SortChanged;
    public void SortBy(TeacherSortField field) {
        if (_currentTeacherSort?.Field == field) _currentTeacherSort?.Toggle();
        else _currentTeacherSort = new TeacherSorting(field, SortDirection.Ascending);
        OnPropertyChanged(nameof(CurrentSort));
        OnPropertyChanged(nameof(CurrentSortDirection));
        OnPropertyChanged(nameof(SortDirectionIcon));
        OnPropertyChanged(nameof(IsSortedByName));
        OnPropertyChanged(nameof(IsSortedBySurname));
        OnPropertyChanged(nameof(IsSortedByGender));
        OnPropertyChanged(nameof(IsSortedByDate));
        OnPropertyChanged(nameof(IsSortedByPhoneNumber));
        OnPropertyChanged(nameof(IsSortedByEmailAddress));
        OnPropertyChanged(nameof(IsSortedByPassword));
        OnPropertyChanged(nameof(IsSortedByLanguageTeacher));
        OnPropertyChanged(nameof(IsSortedByLanguageLevelTeacher));
        OnPropertyChanged(nameof(IsSortedByDateAdded));
        SortChanged?.Invoke();
    }
    public IReadOnlyList<T> Apply<T>(IEnumerable<T> items, Func<IEnumerable<T>, IReadOnlyList<T>> sortStrategy)=>sortStrategy(items);

}