using System.Collections.ObjectModel;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ExamEnrollmentDashboardViewModel : BaseViewModel
{
    private readonly ExamEnrollmentService _examEnrollmentService;
    private readonly StudentService _studentService;
    private readonly long _teacherId;

    public ObservableCollection<ExamEnrollmentGroupViewModel> Exams { get; } = [];
    public ObservableCollection<ExamEnrollmentGroupViewModel> ActiveExams { get; } = [];

    public ExamEnrollmentDashboardViewModel(
        ExamEnrollmentService examEnrollmentService,
        StudentService studentService,
        long teacherId)
    {
        _examEnrollmentService = examEnrollmentService;
        _studentService = studentService;
        _teacherId = teacherId;
    }

    public void Load(long? gradingExamId = null)
    {
        Exams.Clear();
        ActiveExams.Clear();

        Dictionary<LangSchool.Application.Domain.ExamSession, List<LangSchool.Application.Domain.ExamEnrollment>> grouped =
            _examEnrollmentService.GetEnrollmentsForExamsInNextFiveDays(_teacherId);

        foreach (var pair in grouped.OrderBy(pair => pair.Key.ExamDateTime))
        {
            bool isGradingMode = gradingExamId == pair.Key.Id && pair.Key.IsFinished();
            var enrollments = pair.Value
                .Select(enrollment => new ExamEnrollmentViewModel(
                    enrollment,
                    _studentService.GetStudentById(enrollment.StudentId),
                    isGradingMode))
                .ToList();

            var examGroup = new ExamEnrollmentGroupViewModel(
                new ExamSessionViewModel(pair.Key, showActions: false),
                isGradingMode,
                enrollments);
            if (pair.Key.IsActive() || pair.Key.IsFinished())
            {
                ActiveExams.Add(examGroup);
            }
            else
            {
                Exams.Add(examGroup);
            }
        }
    }
}
