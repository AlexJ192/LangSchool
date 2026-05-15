namespace LangSchool.Uix.ViewModels;

using System.Collections.ObjectModel;

public class ExamEnrollmentGroupViewModel : BaseViewModel
{
    public ExamSessionViewModel Exam { get; }
    public ObservableCollection<ExamEnrollmentViewModel> Enrollments { get; } = [];
    public int EnrollmentCount => Enrollments.Count;

    public ExamEnrollmentGroupViewModel(
        ExamSessionViewModel exam,
        IEnumerable<ExamEnrollmentViewModel>? enrollments = null)
    {
        Exam = exam;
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
