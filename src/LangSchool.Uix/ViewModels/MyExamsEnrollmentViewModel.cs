using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class MyExamsEnrollmentViewModel : BaseViewModel
{
    private readonly long _studentId;
    private readonly IExamEnrollmentService _examEnrollmentService;
    
    private ExamSessionViewModel? _selectedExam;
    public ExamSessionViewModel? SelectedExam
    {
        get => _selectedExam;
        set
        {
            _selectedExam = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanCancelExam));
        }
    }
    
    public ObservableCollection<ExamSessionViewModel> UpcomingExams { get; } = new();
    public ObservableCollection<ExamSessionViewModel> CompletedExams { get; } = new();
    
    public MyExamsEnrollmentViewModel(long studentId, IExamEnrollmentService examEnrollmentService)
    {
        _studentId = studentId;
        _examEnrollmentService = examEnrollmentService;
    }
    public bool CanCancelExam => SelectedExam != null && _examEnrollmentService.CanCancelExamEnrollment(_studentId, SelectedExam.Id);
    public bool HasUpcomingExams => UpcomingExams.Count > 0;
    public bool HasCompletedExams => CompletedExams.Count > 0;
    public bool NoCompletedExams => CompletedExams.Count == 0;
    
    public async Task LoadData()
    {
        var allEnrollments = _examEnrollmentService.GetExamEnrollmentsForStudent(_studentId);
        
        UpcomingExams.Clear();
        CompletedExams.Clear();
        
        foreach (var enrollment in allEnrollments) {
            var exam = _examEnrollmentService.GetExamById(enrollment.ExamId);
            if (exam == null) continue;
            
            var viewModel = new ExamSessionViewModel(exam);
            
            switch (enrollment.Status)
            {
                case ExamEnrollmentStatus.Accepted:
                    UpcomingExams.Add(viewModel);
                    break;
                case ExamEnrollmentStatus.Passed:
                    viewModel.Grade = _examEnrollmentService.GetGradeForExam(_studentId, exam.Id);
                    viewModel.ExamStatus = "Položio";
                    CompletedExams.Add(viewModel);
                    break;
                case ExamEnrollmentStatus.Failed:
                    viewModel.Grade = _examEnrollmentService.GetGradeForExam(_studentId, exam.Id);
                    viewModel.ExamStatus = "Pao";
                    CompletedExams.Add(viewModel);
                    break;
            }
        }
        
        OnPropertyChanged(nameof(HasUpcomingExams));
        OnPropertyChanged(nameof(HasCompletedExams));
        OnPropertyChanged(nameof(NoCompletedExams));
    }
    
    public async Task CancelExam()
    {
        if (SelectedExam == null)
            throw new InvalidOperationException("Izaberite ispit koji želite da otkažete!");
        
        _examEnrollmentService.CancelExamEnrollment(_studentId, SelectedExam.Id);
        await LoadData();
        SelectedExam = null;
    }
    
    public void ClearSelection()
    {
        SelectedExam = null;
    }
}