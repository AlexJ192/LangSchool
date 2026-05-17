using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class WithdrawalSurveyViewModel : BaseViewModel
{
    private readonly WithdrawalService _withdrawalService;
    private readonly long _studentId;
    private readonly long _courseId;
    private readonly Action _onSuccess;
    private readonly Action<string> _onError;
    
    public WithdrawalSurveyViewModel(WithdrawalService withdrawalService, long studentId, long courseId, string courseName,Action onSuccess, Action<string> onError)
    {
        _withdrawalService = withdrawalService;
        _studentId = studentId;
        _courseId = courseId;
        _onSuccess = onSuccess;
        _onError = onError;
        Title = $"Odustajanje od kursa {courseName}";
    }
    public string Title { get; }
    
    public void SubmitRequest(string expectations, string metExpectations, string unmetExpectations, string withdrawalReason)
    {
        if (string.IsNullOrWhiteSpace(expectations) || string.IsNullOrWhiteSpace(withdrawalReason))
        {
            _onError("Molimo Vas popunite polja 'Šta ste očekivali' i 'Razlog odustajanja'.");
            return;
        }
        try
        {
            _withdrawalService.RequestWithdrawal(_studentId, _courseId, expectations, metExpectations, unmetExpectations, withdrawalReason);
            _onSuccess();
        }
        catch (Exception ex)
        {
            _onError(ex.Message);
        }
    }
}
    