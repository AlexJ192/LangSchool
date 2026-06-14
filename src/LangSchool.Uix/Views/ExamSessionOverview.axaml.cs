using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.FileSystem.Repositories;

namespace LangSchool.Uix.Views;

public partial class ExamSessionOverview : Window
{
    private readonly bool _isStudent;
    private readonly ExamSessionDbRepository _sessionRepository = new();
    private readonly ExamSessionService _examSessionService = new(new CourseCsvRepository());
    private readonly SmartExaminerAssignmentService _smartExaminerAssignmentService = new();
    private readonly long _teacherId;
    private readonly bool _isDirector;
    private long? _editingSessionId;

    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];

    public ExamSessionOverview(long teacherId, bool isStudent = false, bool isDirector = false)
    {
        _isStudent = isStudent;
        _teacherId = teacherId;
        _isDirector = isDirector;
        InitializeComponent();
        DataContext = this;
        LoadSessionsWraper();
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e) => LoadSessionsWraper();

    private void CreateSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!TryParseForm(out var language, out var languageLevel, out var examDateTime, out var maxStudents))
        {
            return;
        }

        try
        {
            if (_isDirector && !_editingSessionId.HasValue)
            {
                var bestTeacher = _smartExaminerAssignmentService.FindBestExaminer(language, languageLevel, examDateTime);
                if (bestTeacher == null)
                {
                    ShowMessage("Nije pronađen odgovarajući ispitivač za zadati termin.", isError: true);
                    return;
                }
                _examSessionService.Create(bestTeacher.Id, language, languageLevel, examDateTime, maxStudents);
                ShowMessage($"Predavač {bestTeacher.Name} {bestTeacher.Surname} je uspešno dodeljen ispitu.", isError: true);
            }
            if (_editingSessionId.HasValue)
            {
                _examSessionService.Update(_editingSessionId.Value, _teacherId, language, languageLevel, examDateTime, maxStudents);
                ShowMessage("Termin je uspešno ažuriran.", isError: false);
            }
            else
            {
                _examSessionService.Create(_teacherId, language, languageLevel, examDateTime, maxStudents);
                ShowMessage("Termin je uspešno dodat.", isError: false);
            }

            LoadSessions();
            ClearForm();
        }
        catch (Exception ex)
        {
            ShowMessage(ex.Message, isError: true);
        }
    }

    private void EditSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session })
        {
            return;
        }

        _editingSessionId = session.Id;
        PopulateForm(session);
        CreateOrSaveButton.Content = "Sačuvaj izmenu";
    }

    private async void CancelSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session })
        {
            return;
        }

        if (!await ConfirmSessionCancellationAsync(session))
        {
            return;
        }

        CancelSession(session);
    }

    private void CancelSession(ExamSessionViewModel selectedSession)
    {
        try
        {
            _examSessionService.Cancel(selectedSession.Id);
            ShowMessage("Termin je uspešno otkazan.", isError: false);
            LoadSessions();
            ClearForm();
        }
        catch (Exception ex)
        {
            ShowMessage(ex.Message, isError: true);
        }
    }

    private async Task<bool> ConfirmSessionCancellationAsync(ExamSessionViewModel selectedSession)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
        {
            ShowMessage("Nije moguće prikazati potvrdu otkazivanja termina.", isError: true);
            return false;
        }

        bool isConfirmed = false;
        var confirmationWindow = new Window
        {
            Title = "Potvrda otkazivanja",
            Width = 420,
            Height = 170,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var confirmButton = new Button { Content = "Da, otkaži", MinWidth = 100 };
        var closeButton = new Button { Content = "Ne", MinWidth = 100 };

        confirmButton.Click += (_, _) =>
        {
            isConfirmed = true;
            confirmationWindow.Close();
        };
        closeButton.Click += (_, _) => confirmationWindow.Close();

        confirmationWindow.Content = new StackPanel
        {
            Spacing = 14,
            Margin = new Thickness(16),
            Children =
            {
                new TextBlock
                {
                    Text = $"Da li ste sigurni da želite da otkažete termin za {selectedSession.Language} ({selectedSession.ExamDateTime})?",
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Children = { closeButton, confirmButton }
                }
            }
        };

        await confirmationWindow.ShowDialog(owner);
        return isConfirmed;
    }

    private void SearchSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        string? languageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text)
            ? null
            : LanguageFilterBox.Text.Trim();

        LanguageLevel? levelFilter = null;
        if (LevelFilterComboBox.SelectedItem is ComboBoxItem selectedLevelItem &&
            selectedLevelItem.Content?.ToString() is { } selectedLevelText)
        {
            levelFilter = Enum.Parse<LanguageLevel>(selectedLevelText, ignoreCase: true);
        }

        DateOnly? startDateFilter = StartDateFromPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateFromPicker.SelectedDate.Value.DateTime)
            : null;
        DateOnly? endDateFilter = StartDateToPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDateToPicker.SelectedDate.Value.DateTime)
            : null;

        int? maxStudentsFilter = null;

        LoadSessionsWraper(languageFilter, levelFilter, startDateFilter, endDateFilter, maxStudentsFilter);
    }

    private void ResetSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = null;
        LevelFilterComboBox.SelectedItem = null;
        StartDateFromPicker.SelectedDate = null;
        StartDateToPicker.SelectedDate = null;
        LoadSessionsWraper();
    }

    private void PopulateForm(ExamSessionViewModel selectedSession)
    {
        LanguageTextBox.Text = selectedSession.Language;
        SetComboBoxText(LanguageLevelComboBox, selectedSession.LanguageLevel);
        if (DateTime.TryParse(selectedSession.ExamDateTime, out var examDateTime))
        {
            ExamDatePicker.SelectedDate = examDateTime;
            ExamTimePicker.SelectedTime = new TimeSpan(examDateTime.Hour, examDateTime.Minute, 0);
        }
        MaxStudentsTextBox.Text = selectedSession.MaxStudents.ToString();
    }

    private void LoadSessions(
        string? languageFilter = null,
        LanguageLevel? levelFilter = null,
        DateOnly? startDateFilter = null,
        DateOnly? endDateFilter = null,
        int? maxStudentsFilter = null)
    {
        Sessions.Clear();
        var allSessions = _sessionRepository.GetByTeacherId(_teacherId);
        var filteredSessions = FilterSessions(allSessions, languageFilter, levelFilter, startDateFilter, endDateFilter, maxStudentsFilter);

        foreach (var session in filteredSessions)
        {
            Sessions.Add(new ExamSessionViewModel(session,showActions:true));
        }

        ClearMessage();
    }

    private void LoadAvailableSessions(
        string? languageFilter = null,
        LanguageLevel? levelFilter = null,
        DateOnly? startDateFilter = null,
        DateOnly? endDateFilter = null,
        int? maxStudentsFilter = null)
    {
        Sessions.Clear();
        var allSessions = _examSessionService.GetAvailableSessions();
        var filteredSessions = FilterSessions(allSessions, languageFilter, levelFilter, startDateFilter, endDateFilter, maxStudentsFilter);

        foreach (var session in filteredSessions)
        {
            Sessions.Add(new ExamSessionViewModel(session,showActions:false));
        }
        
        ClearMessage();
    }

    private void LoadSessionsWraper(
        string? languageFilter = null,
        LanguageLevel? levelFilter = null,
        DateOnly? startDateFilter = null,
        DateOnly? endDateFilter = null,
        int? maxStudentsFilter = null)
    {
        if (_isStudent)
        {
            LoadAvailableSessions(languageFilter, levelFilter,
                startDateFilter, endDateFilter, maxStudentsFilter);
            HideComponents();
        }
        else if (_isDirector)
        {
            LoadAllSessions(languageFilter, levelFilter, 
                startDateFilter, endDateFilter, maxStudentsFilter);
        }
        else
        {
            LoadSessions(languageFilter, levelFilter, startDateFilter,
                endDateFilter, maxStudentsFilter);
        }
    }

    private static List<ExamSession> FilterSessions(
        IEnumerable<ExamSession> sessions,
        string? languageFilter,
        LanguageLevel? levelFilter,
        DateOnly? startDateFilter,
        DateOnly? endDateFilter,
        int? maxStudentsFilter)
    {
        IEnumerable<ExamSession> filtered = sessions;

        if (!string.IsNullOrWhiteSpace(languageFilter))
        {
            filtered = filtered.Where(session =>
                session.Language.Contains(languageFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (levelFilter.HasValue)
        {
            filtered = filtered.Where(session => session.LanguageLevel == levelFilter.Value);
        }

        if (startDateFilter.HasValue)
        {
            filtered = filtered.Where(session =>
                DateOnly.FromDateTime(session.ExamDateTime) >= startDateFilter.Value);
        }

        if (endDateFilter.HasValue)
        {
            filtered = filtered.Where(session =>
                DateOnly.FromDateTime(session.ExamDateTime) <= endDateFilter.Value);
        }

        if (maxStudentsFilter.HasValue)
        {
            filtered = filtered.Where(session => session.MaxStudents == maxStudentsFilter.Value);
        }

        return filtered.ToList();
    }

    private bool TryParseForm(
        out string language,
        out LanguageLevel languageLevel,
        out DateTime examDateTime,
        out int maxStudents)
    {
        language = LanguageTextBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(language))
        {
            ShowMessage("Jezik je obavezan.", isError: true);
            languageLevel = default;
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (!TryGetLanguageLevel(out languageLevel))
        {
            ShowMessage("Nivo jezika nije validan.", isError: true);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (ExamDatePicker.SelectedDate == null)
        {
            ShowMessage("Datum ispita je obavezan.", isError: true);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (ExamTimePicker.SelectedTime == null)
        {
            ShowMessage("Vreme ispita je obavezno.", isError: true);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        var date = ExamDatePicker.SelectedDate.Value;
        var time = ExamTimePicker.SelectedTime.Value;
        examDateTime = date.Date + time;

        if (!int.TryParse(MaxStudentsTextBox.Text?.Trim(), out maxStudents) || maxStudents <= 0)
        {
            ShowMessage("Maksimalan broj učenika mora biti pozitivan broj.", isError: true);
            return false;
        }
        
        if (examDateTime <= DateTime.Now)
        {
            ShowMessage("Datum i vreme ispita moraju biti u budućnosti.", isError: true);
            return false;
        }
        
        return true;
    }

    private bool TryGetLanguageLevel(out LanguageLevel languageLevel)
    {
        var selectedLevel = (LanguageLevelComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        return Enum.TryParse(selectedLevel, ignoreCase: true, out languageLevel);
    }

    private static void SetComboBoxText(ComboBox comboBox, string text)
    {
        foreach (var item in comboBox.Items.OfType<ComboBoxItem>())
        {
            if (string.Equals(item.Content?.ToString(), text, StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedItem = item;
                return;
            }
        }
    }

    private void ClearForm()
    {
        _editingSessionId = null;
        LanguageTextBox.Text = "";
        ExamDatePicker.SelectedDate = null;
        ExamTimePicker.SelectedTime = null;
        MaxStudentsTextBox.Text = "";
        LanguageLevelComboBox.SelectedIndex = 0;
        CreateOrSaveButton.Content = "Dodaj termin";
    }

    private void ShowMessage(string message, bool isError)
    {
        MessageTextBlock.Text = message;
        MessageTextBlock.Foreground = isError ? Avalonia.Media.Brushes.Red : Avalonia.Media.Brushes.Green;
        MessageTextBlock.IsVisible = true;
    }

    private void ClearMessage()
    {
        MessageTextBlock.Text = "";
        MessageTextBlock.IsVisible = false;
    }

    private void HideComponents()
    {
        ManagmentHeader.IsVisible = false;
        ManagmentHeader.IsVisible = false;
        ManagmentBlock.IsVisible = false;
    }
    private void LoadAllSessions(string? languageFilter = null, LanguageLevel? levelFilter = null, DateOnly? startDateFilter = null, DateOnly? endDateFilter = null, int? maxStudentsFilter = null)
    {
        Sessions.Clear();
        var allSessions = _examSessionService.GetAll();  
        var filteredSessions = FilterSessions(allSessions, languageFilter, levelFilter, startDateFilter, endDateFilter, maxStudentsFilter);

        var teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository());
    
        foreach (var session in filteredSessions)
        {
            Sessions.Add(new ExamSessionViewModel(session, showActions: true, teacherService));
        }
        ClearMessage();
    }
}
