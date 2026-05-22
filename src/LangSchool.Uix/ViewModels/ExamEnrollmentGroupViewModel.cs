namespace LangSchool.Uix.ViewModels;

using System.Collections.ObjectModel;
using LangSchool.Application.Domain;

public class ExamEnrollmentGroupViewModel : BaseViewModel
{
    public ExamSessionViewModel Exam { get; }
    public ObservableCollection<ExamEnrollmentViewModel> Enrollments { get; } = [];
    public bool IsGradingMode { get; }
    public int EnrollmentCount => Enrollments.Count;
    public bool CanConfirmExam => Exam.Status == ExamSessionStatus.Scheduled;
    public bool CanStartExam => Exam.Status == ExamSessionStatus.Confirmed && DateTime.Now >= Exam.ExamDateTimeValue;
    public bool CanFinishExam => Exam.Status == ExamSessionStatus.Active && DateTime.Now >= Exam.ExamDateTimeValue + ExamSession.DURATION;
    public bool IsActiveExam => Exam.Status == ExamSessionStatus.Active;

    public ExamEnrollmentGroupViewModel(
        ExamSessionViewModel exam,
        bool isGradingMode = false,
        IEnumerable<ExamEnrollmentViewModel>? enrollments = null)
    {
        Exam = exam;
        IsGradingMode = isGradingMode;
        if (enrollments is null)
        {
            return;
        }

        foreach (ExamEnrollmentViewModel enrollment in enrollments)
        {
            Enrollments.Add(enrollment);
        }
    }
}
