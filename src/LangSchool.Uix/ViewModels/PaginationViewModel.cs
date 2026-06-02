namespace LangSchool.Uix.ViewModels;

public class PaginationViewModel : BaseViewModel {
    private int _currentPage = 1;
    private int _itemsPerPage = 8;
    private int _totalItems;
    private readonly List<int> _itemsPerPageOptions = new() { 5, 8, 10, 15 };
    public int CurrentPage {
        get => _currentPage;
        set {
            if (value < 1) value = 1;
            if (value > TotalPages) value = TotalPages;
            if (SetProperty(ref _currentPage, value)) {
                OnPropertyChanged(nameof(CanGoPrevious));
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(PageInfo));
                PageChanged?.Invoke();
            }
        }
    }
    public int ItemsPerPage {
        get => _itemsPerPage;
        set {
            if (SetProperty(ref _itemsPerPage, value)) {
                CurrentPage = 1;
                OnPropertyChanged(nameof(TotalPages));
                OnPropertyChanged(nameof(PageInfo));
                PageChanged?.Invoke();
            }
        }
    }
    public int TotalItems {
        get => _totalItems;
        set {
            if (SetProperty(ref _totalItems, value)) {
                OnPropertyChanged(nameof(TotalPages));
                OnPropertyChanged(nameof(HasPages));
                OnPropertyChanged(nameof(CanGoPrevious));
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(PageInfo));
            }
        }
    } 
    public int TotalPages => TotalItems > 0 ? (int)Math.Ceiling((double)TotalItems / ItemsPerPage) : 1;
    public bool HasPages => TotalPages > 1;
    public bool CanGoPrevious => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;
    public string PageInfo => $"Strana {CurrentPage} od {TotalPages}";
    public List<int> ItemsPerPageOptions => _itemsPerPageOptions;
    public event Action? PageChanged;
    public void FirstPage() => CurrentPage = 1;
    public void PreviousPage() => CurrentPage--;
    public void NextPage() => CurrentPage++;
    public void LastPage() => CurrentPage = TotalPages;
    public IReadOnlyList<T> Apply<T>(IEnumerable<T> items) => items.Skip((CurrentPage - 1) * ItemsPerPage).Take(ItemsPerPage).ToList().AsReadOnly();
}