using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using LangSchool.Application.Domain;
using LangSchool.Application.Services.DTOs.ExamSession;
using LangSchool.Uix.ViewModels;
using System;

namespace LangSchool.Uix.Views;

public partial class ExamSessionOverview : Window
{
    private readonly ExamSessionOverviewViewModel _viewModel;

    public ExamSessionOverview(ExamSessionOverviewViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;  

     
        _viewModel.LoadSessions();
    }

   
    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.LoadSessions();
    }

    private void SearchSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        string? languageFilter = string.IsNullOrWhiteSpace(LanguageFilterBox.Text) ? null : LanguageFilterBox.Text.Trim();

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

        _viewModel.SetFilters(languageFilter, levelFilter, startDateFilter, endDateFilter);
        _viewModel.LoadSessions();
        ClearMessage();
    }

    private void ResetSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        LanguageFilterBox.Text = null;
        LevelFilterComboBox.SelectedItem = null;
        StartDateFromPicker.SelectedDate = null;
        StartDateToPicker.SelectedDate = null;
        _viewModel.ResetFilters();
        ClearMessage();
    }
    
    private async void CreateSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!TryParseForm(out var language, out var languageLevel, out var examDateTime, out var maxStudents))
            return;

        var (success, message) = _viewModel.CreateSession(language, languageLevel, examDateTime, maxStudents);
        ShowStatusMessage(message, success);

        if (success)
        {
            ClearForm();
        }
    }

    private void EditSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session }) return;
        PopulateForm(session);
        CreateOrSaveButton.Content = "Sačuvaj izmenu";
        _viewModel.SetEditingSessionId(session.Id);
    }
    
    private async void CancelSessionButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session }) return;
        if (!await ConfirmSessionCancellationAsync(session)) return;

        var (success, message) = _viewModel.CancelSession(session);
        ShowStatusMessage(message, success);
        if (success)
        {
            ClearForm();
        }
    }

    private async void UndoTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session }) return;
        var (success, message) = _viewModel.UndoTeacher(session);
        ShowStatusMessage(message, success);
        if (success)
        {
            ClearForm();
        }
    }

    private async void RedoTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: ExamSessionViewModel session }) return;
        if (session.TeacherId != 0)
        {
            ShowStatusMessage("Već postoji ispitivač za ispit!", false);
            return;
        }

        var (success, message) = _viewModel.RedoTeacher(
            session,
            session.Language,
            Enum.Parse<LanguageLevel>(session.LanguageLevel),
            session.ExamDateTimeValue,
            session.MaxStudents);

        ShowStatusMessage(message, success);
        if (success)
        {
            ClearForm();
        }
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

    private void ClearForm()
    {
        _viewModel.ClearEditingSessionId();
        LanguageTextBox.Text = "";
        ExamDatePicker.SelectedDate = null;
        ExamTimePicker.SelectedTime = null;
        MaxStudentsTextBox.Text = "";
        LanguageLevelComboBox.SelectedIndex = 0;
        CreateOrSaveButton.Content = "Dodaj termin";
        ClearMessage();
    }

    private bool TryParseForm(out string language, out LanguageLevel languageLevel, out DateTime examDateTime, out int maxStudents)
    {
        language = LanguageTextBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(language))
        {
            ShowStatusMessage("Jezik je obavezan.", false);
            languageLevel = default;
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (!TryGetLanguageLevel(out languageLevel))
        {
            ShowStatusMessage("Nivo jezika nije validan.", false);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (ExamDatePicker.SelectedDate == null)
        {
            ShowStatusMessage("Datum ispita je obavezan.", false);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        if (ExamTimePicker.SelectedTime == null)
        {
            ShowStatusMessage("Vreme ispita je obavezno.", false);
            examDateTime = default;
            maxStudents = default;
            return false;
        }

        var date = ExamDatePicker.SelectedDate.Value;
        var time = ExamTimePicker.SelectedTime.Value;
        examDateTime = date.Date + time;

        if (!int.TryParse(MaxStudentsTextBox.Text?.Trim(), out maxStudents) || maxStudents <= 0)
        {
            ShowStatusMessage("Maksimalan broj učenika mora biti pozitivan broj.", false);
            return false;
        }

        if (examDateTime <= DateTime.Now)
        {
            ShowStatusMessage("Datum i vreme ispita moraju biti u budućnosti.", false);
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

    private async Task<bool> ConfirmSessionCancellationAsync(ExamSessionViewModel selectedSession)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
        {
            ShowStatusMessage("Nije moguće prikazati potvrdu otkazivanja termina.", false);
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

        confirmButton.Click += (_, _) => { isConfirmed = true; confirmationWindow.Close(); };
        closeButton.Click += (_, _) => confirmationWindow.Close();

        confirmationWindow.Content = new StackPanel
        {
            Spacing = 14,
            Margin = new Thickness(16),
            Children = {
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

    private void ShowStatusMessage(string message, bool isSuccess)
    {
        MessageTextBlock.Text = message;
        MessageTextBlock.Foreground = isSuccess ? Avalonia.Media.Brushes.Green : Avalonia.Media.Brushes.Red;
        MessageTextBlock.IsVisible = true;
    }

    private void ClearMessage()
    {
        MessageTextBlock.Text = "";
        MessageTextBlock.IsVisible = false;
    }
    
    private void HideComponents()
    {
        if (_viewModel.IsStudentMode)
        {
            ManagmentHeader.IsVisible = false;
            ManagmentBlock.IsVisible = false;
        }
        else
        {
            ManagmentHeader.IsVisible = true;
            ManagmentBlock.IsVisible = true;
        }
    }
}