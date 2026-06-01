using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class SortingViewModel : BaseViewModel {
    private CourseSorting? _currentSort;
    public CourseSorting? CurrentSort => _currentSort;
    public SortDirection CurrentSortDirection => _currentSort?.Direction ?? SortDirection.Ascending;
    public string SortDirectionIcon => CurrentSortDirection == SortDirection.Ascending ? "^" : "v";
    public bool IsSortedByLanguage => _currentSort?.Field == CourseSortField.Language;
    public bool IsSortedByLanguageLevel => _currentSort?.Field == CourseSortField.LanguageLevel;
    public bool IsSortedByStartDate => _currentSort?.Field == CourseSortField.StartDate;
    public bool IsSortedByDuration => _currentSort?.Field == CourseSortField.DurationInWeeks;
    public bool IsSortedByStatus => _currentSort?.Field == CourseSortField.Status;
    public bool IsSortedByOnline => _currentSort?.Field == CourseSortField.IsOnline;
    public event Action? SortChanged;
    public void SortBy(CourseSortField field) {
        if (_currentSort?.Field == field) _currentSort?.Toggle();
        else _currentSort = new CourseSorting(field, SortDirection.Ascending);
        OnPropertyChanged(nameof(CurrentSort));
        OnPropertyChanged(nameof(CurrentSortDirection));
        OnPropertyChanged(nameof(SortDirectionIcon));
        OnPropertyChanged(nameof(IsSortedByLanguage));
        OnPropertyChanged(nameof(IsSortedByLanguageLevel));
        OnPropertyChanged(nameof(IsSortedByStartDate));
        OnPropertyChanged(nameof(IsSortedByDuration));
        OnPropertyChanged(nameof(IsSortedByStatus));
        OnPropertyChanged(nameof(IsSortedByOnline));
        SortChanged?.Invoke();
    }
    public IReadOnlyList<T> Apply<T>(IEnumerable<T> items, Func<IEnumerable<T>, IReadOnlyList<T>> sortStrategy)=>sortStrategy(items);
    
}