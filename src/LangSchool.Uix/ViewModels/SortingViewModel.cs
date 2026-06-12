using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class SortingViewModel : BaseViewModel {
    private CourseSorting? _currentSort;
    public CourseSorting? CurrentSort => _currentSort;
    public SortDirection CurrentSortDirection => _currentSort?.Direction ?? SortDirection.Ascending;
    private TeacherSorting? _currentTeacherSort;
    public TeacherSorting? CurrentSortTeacher => _currentTeacherSort;
    public string SortDirectionIcon => CurrentSortDirection == SortDirection.Ascending ? "^" : "v";
    public bool IsSortedByLanguage => _currentSort?.Field == CourseSortField.Language;
    public bool IsSortedByLanguageLevel => _currentSort?.Field == CourseSortField.LanguageLevel;
    public bool IsSortedByStartDate => _currentSort?.Field == CourseSortField.StartDate;
    public bool IsSortedByDuration => _currentSort?.Field == CourseSortField.DurationInWeeks;
    public bool IsSortedByStatus => _currentSort?.Field == CourseSortField.Status;
    public bool IsSortedByOnline => _currentSort?.Field == CourseSortField.IsOnline;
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

    public void SortBy(CourseSortField field)
    {
        if (_currentSort?.Field == field) _currentSort?.Toggle();
        else _currentSort = new CourseSorting(field, SortDirection.Ascending);
    }

    public void SortBy(TeacherSortField field) {
        if (_currentTeacherSort?.Field == field) _currentTeacherSort?.Toggle();
        else _currentTeacherSort = new TeacherSorting(field, SortDirection.Ascending);
        OnPropertyChanged(nameof(CurrentSort));
        OnPropertyChanged(nameof(CurrentSortDirection));
        OnPropertyChanged(nameof(SortDirectionIcon));
        OnPropertyChanged(nameof(IsSortedByLanguage));
        OnPropertyChanged(nameof(IsSortedByLanguageLevel));
        OnPropertyChanged(nameof(IsSortedByStartDate));
        OnPropertyChanged(nameof(IsSortedByDuration));
        OnPropertyChanged(nameof(IsSortedByStatus));
        OnPropertyChanged(nameof(IsSortedByOnline));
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