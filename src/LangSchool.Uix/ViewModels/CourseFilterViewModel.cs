using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.Course;
namespace LangSchool.Uix.ViewModels;
public class CourseFilterViewModel : BaseViewModel {
    private string _languageFilter = string.Empty;
    private LanguageLevel? _levelFilter;
    private DateOnly? _startDate;
    private DateOnly? _endDate;
    private int? _durationFilter;
    private bool? _isOnlineFilter;
    public string LanguageFilter {
        get => _languageFilter;
        set => SetProperty(ref _languageFilter, value);
    }
    public LanguageLevel? LevelFilter {
        get => _levelFilter;
        set => SetProperty(ref _levelFilter, value);
    }
    public DateOnly? StartDate {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }
    public DateOnly? EndDate {
        get => _endDate;
        set => SetProperty(ref _endDate, value);
    }
    public int? DurationFilter {
        get => _durationFilter;
        set => SetProperty(ref _durationFilter, value);
    }
    public bool? IsOnlineFilter {
        get => _isOnlineFilter;
        set => SetProperty(ref _isOnlineFilter, value);
    }
    public bool HasAnyFilter => !string.IsNullOrWhiteSpace(LanguageFilter) || LevelFilter.HasValue || StartDate.HasValue || EndDate.HasValue || (DurationFilter.HasValue && DurationFilter.Value > 0) || IsOnlineFilter.HasValue;
    public void Reset() {
        LanguageFilter = string.Empty;
        LevelFilter = null;
        StartDate = null;
        EndDate = null;
        DurationFilter = null;
        IsOnlineFilter = null;
    }
    public IReadOnlyList<CourseDisplayDto> Apply(IEnumerable<CourseDisplayDto> courses) {
        var filtered = courses.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(LanguageFilter)) filtered = filtered.Where(c => c.Language.Contains(LanguageFilter, StringComparison.OrdinalIgnoreCase));
        if (LevelFilter.HasValue) filtered = filtered.Where(c => c.LanguageLevel == LevelFilter.Value);
        if (StartDate.HasValue) filtered = filtered.Where(c => c.StartDate >= StartDate.Value);
        if (EndDate.HasValue) filtered = filtered.Where(c => c.StartDate <= EndDate.Value);
        if (DurationFilter.HasValue && DurationFilter.Value > 0) filtered = filtered.Where(c => c.DurationInWeeks == DurationFilter.Value);
        if (IsOnlineFilter.HasValue) filtered = filtered.Where(c => c.IsOnline == IsOnlineFilter.Value);
        return filtered.ToList().AsReadOnly();
    }
}