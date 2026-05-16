using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class WithdrawalSurveyWindow : Window
{
    private readonly WithdrawalSurveyViewModel _viewModel;
    
    public WithdrawalSurveyWindow(WithdrawalService withdrawalService, long studentId, long courseId, string courseName, Action onSuccess)
    {
        InitializeComponent();
        
        _viewModel = new WithdrawalSurveyViewModel(
            withdrawalService, 
            studentId, 
            courseId, 
            courseName,
            onSuccess,
            ShowError);
        
        DataContext = _viewModel;
    }
    private void SubmitButton_Click(object? sender, RoutedEventArgs e)
    {
        var expectations = ExpectationsBox.Text?.Trim() ?? "";
        var metExpectations = MetExpectationsBox.Text?.Trim() ?? "";
        var unmetExpectations = UnmetExpectationsBox.Text?.Trim() ?? "";
        var withdrawalReason = ReasonBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(expectations))
        {
            ShowError("Molimo Vas popunite polje 'Šta ste očekivali od kursa?'.");
            return;
        }
    
        if (string.IsNullOrWhiteSpace(metExpectations))
        {
            ShowError("Molimo Vas popunite polje 'Koja očekivanja su ispunjena?'.");
            return;
        }
    
        if (string.IsNullOrWhiteSpace(unmetExpectations))
        {
            ShowError("Molimo Vas popunite polje 'Koja očekivanja nisu ispunjena?'.");
            return;
        }
    
        if (string.IsNullOrWhiteSpace(withdrawalReason))
        {
            ShowError("Molimo Vas popunite polje 'Razlog odustajanja'.");
            return;
        }
    
        try
        {
            _viewModel.SubmitRequest(expectations, metExpectations, unmetExpectations, withdrawalReason);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        Close();
    }
    private void CancelButton_Click(object? sender, RoutedEventArgs e) => Close();
    private void ShowError(string message)
    {
        ErrorMessage.Text = message;
        ErrorMessage.IsVisible = true;
    }
}