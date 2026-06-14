using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class WithdrawalOverviewViewModel : BaseViewModel
{
    private readonly WithdrawalService _withdrawalService;
    private readonly StudentDbRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly long _teacherId;
    
    public WithdrawalOverviewViewModel(WithdrawalService withdrawalService, long teacherId)
    {
        _withdrawalService = withdrawalService;
        _teacherId = teacherId;
        _studentRepository = Injector.CreateInstance<StudentDbRepository>();
        _courseRepository = Injector.CreateInstance<ICourseRepository>();
    }
    public List<WithdrawalItem> GetWithdrawalItems()
    {
        var items = new List<WithdrawalItem>();
        var pendingRequests = _withdrawalService.GetPendingWithdrawalsForTeacher(_teacherId);

        foreach (var request in pendingRequests)
        {
            var student = _studentRepository.GetById(request.StudentId);
            var course = _courseRepository.GetById(request.CourseId);

            items.Add(new WithdrawalItem
            {
                Id = request.Id,
                StudentName = student != null ? $"{student.Name} {student.Surname}" : "Nepoznat student",
                CourseName = course != null ? $"{course.Language} {course.LanguageLevel}" : "Nepoznat kurs",
                Expectations = request.Expectations,
                MetExpectations = request.MetExpectations,
                UnmetExpectations = request.UnmetExpectations,
                WithdrawalReason = request.WithdrawalReason,
                RequestDate = request.RequestDate
            });
        }
        return items;
    }
    public void ApproveWithdrawal(long withdrawalId, string? comment)
    {
        _withdrawalService.ApproveWithdrawal(withdrawalId, _teacherId, comment);
    }
    public void RejectWithdrawal(long withdrawalId, string? comment)
    {
        _withdrawalService.RejectWithdrawal(withdrawalId, _teacherId, comment);
    }
}
public class WithdrawalItem
{
    public long Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Expectations { get; set; } = string.Empty;
    public string MetExpectations { get; set; } = string.Empty;
    public string UnmetExpectations { get; set; } = string.Empty;
    public string WithdrawalReason { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
}