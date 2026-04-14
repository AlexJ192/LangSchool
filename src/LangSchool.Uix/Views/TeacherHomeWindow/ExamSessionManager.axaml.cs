using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace LangSchool.Uix.Views;

public partial class ExamSessionManager : UserControl
{
    private readonly ExamSessionDbRepository _sessionRepository = new();
    private readonly ExamSessionService _examSessionService = new();
    private long _teacherId;
    private long? _editingSessionId;

    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];

    public ExamSessionManager()
    {
        InitializeComponent();
        DataContext = this;
    }

    public void Initialize(long teacherId)
    {
        _teacherId = teacherId;
        LoadSessions();
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e) => LoadSessions();

    private void CreateSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!TryParseForm(out var language, out var languageLevel, out var examDateTime, out var maxStudents))
        {
            return;
        }

        try
        {
            if (_editingSessionId.HasValue)
            {
                _examSessionService.UpdateSession(_editingSessionId.Value, _teacherId, language, languageLevel, examDateTime, maxStudents);
                ShowMessage("Termin je uspešno ažuriran.", isError: false);
            }
            else
            {
                _examSessionService.CreateSession(_teacherId, language, languageLevel, examDateTime, maxStudents);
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

    private void EntryEditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session })
        {
            return;
        }

        _editingSessionId = session.Id;
        PopulateForm(session);
        CreateOrSaveButton.Content = "Sačuvaj izmenu";
    }

    private async void EntryCancelButton_Click(object? sender, RoutedEventArgs e)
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
            _examSessionService.CancelSession(selectedSession.Id);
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

    private void PopulateForm(ExamSessionViewModel selectedSession)
    {
        LanguageTextBox.Text = selectedSession.Language;
        SetComboBoxText(LanguageLevelComboBox, selectedSession.LanguageLevel);
        ExamDateTimeTextBox.Text = selectedSession.ExamDateTime;
        MaxStudentsTextBox.Text = selectedSession.MaxStudents.ToString();
    }

    private void LoadSessions()
    {
        Sessions.Clear();
        foreach (var session in _sessionRepository.FindByTeacherId(_teacherId))
        {
            Sessions.Add(new ExamSessionViewModel(session));
        }

        ClearMessage();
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

        if (!DateTime.TryParseExact(
                ExamDateTimeTextBox.Text?.Trim(),
                "dd.MM.yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out examDateTime))
        {
            ShowMessage("Datum i vreme moraju biti u formatu dd.MM.yyyy HH:mm.", isError: true);
            maxStudents = default;
            return false;
        }

        if (!int.TryParse(MaxStudentsTextBox.Text?.Trim(), out maxStudents) || maxStudents <= 0)
        {
            ShowMessage("Maksimalan broj učenika mora biti pozitivan broj.", isError: true);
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
        ExamDateTimeTextBox.Text = "";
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
}
