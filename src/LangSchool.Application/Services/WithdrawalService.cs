using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class WithdrawalService
{
    private readonly IWithdrawalRepository _withdrawalRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseEnrollmentRepository _courseEnrollmentRepository;

    public WithdrawalService(IWithdrawalRepository withdrawalRepository, ICourseRepository courseRepository, IStudentRepository studentRepository, ICourseEnrollmentRepository courseEnrollmentRepository)
    {
        _withdrawalRepository = withdrawalRepository;
        _courseRepository = courseRepository;
        _studentRepository = studentRepository;
        _courseEnrollmentRepository = courseEnrollmentRepository;
    }
    public bool CanRequestWithdrawal(long studentId, long courseId)
    {
        var course = _courseRepository.GetById(courseId);
        if (course == null) return false;
        var enrollmentStatus = _courseEnrollmentRepository.GetEnrollmentStatus(studentId, courseId);
        if (enrollmentStatus != EnrollmentStatus.Accepted) return false;
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (course.StartDate > today) return false; 
        if (course.EndDate < today) return false;  
        if ((today.DayNumber - course.StartDate.DayNumber) < 7) return false;
        return !_withdrawalRepository.HasActiveWithdrawal(studentId, courseId);
    }
    public void RequestWithdrawal(long studentId, long courseId, string expectations, string metExpectations, string unmetExpectations, string withdrawalReason)
    {
        if (!CanRequestWithdrawal(studentId, courseId)) throw new InvalidOperationException("Ne možete zatražiti odustajanje od kursa. Proverite da li ste na kursu duže od 7 dana i da već nemate aktivan zahtev.");
        var student = _studentRepository.GetById(studentId);
        if (student == null) throw new InvalidOperationException("Student nije pronađen.");
        var course = _courseRepository.GetById(courseId);
        if (course == null) throw new InvalidOperationException("Kurs nije pronađen.");
        var survey = WithdrawalSurvey.CreateNew(studentId, courseId, expectations, metExpectations, unmetExpectations, withdrawalReason);
        _withdrawalRepository.RequestWithdrawal(survey);
    }
    public void CancelWithdrawalRequest(long studentId, long courseId)
    {
        var survey = _withdrawalRepository.GetStudentAndCourse(studentId, courseId);
        if (survey == null) throw new InvalidOperationException("Nema aktivnog zahteva za odustajanje.");
        if (survey.Status != WithdrawalStatus.Pending) throw new InvalidOperationException("Zahtev je u toku obrade i trenutno se ne može poništiti.");
        _withdrawalRepository.UpdateStatus(survey.Id, WithdrawalStatus.Cancelled);
    }
    public void ApproveWithdrawal(long withdrawalId, long teacherId, string? comment = null)
    {
        var survey = _withdrawalRepository.GetById(withdrawalId);
        if (survey == null) throw new InvalidOperationException("Zahtev nije pronađen.");
        var course = _courseRepository.GetById(survey.CourseId);
        if (course == null || course.TeacherId != teacherId) throw new InvalidOperationException("Ne možete da odobrite ovaj zahtev.");
        if (survey.Status != WithdrawalStatus.Pending) throw new InvalidOperationException("Zahtev je već obrađen.");
        _withdrawalRepository.UpdateStatus(withdrawalId, WithdrawalStatus.Approved, comment);
    }
    public void RejectWithdrawal(long withdrawalId, long teacherId, string? comment = null)
    {
        var survey = _withdrawalRepository.GetById(withdrawalId);
        if (survey == null) throw new InvalidOperationException("Zahtev nije pronađen.");
        var course = _courseRepository.GetById(survey.CourseId);
        if (course == null || course.TeacherId != teacherId) throw new InvalidOperationException("Ne možete da odbijete ovaj zahtev.");
        if (survey.Status != WithdrawalStatus.Pending) throw new InvalidOperationException("Zahtev je već obrađen.");
        _withdrawalRepository.UpdateStatus(withdrawalId, WithdrawalStatus.Rejected, comment);
    }
    public List<WithdrawalSurvey> GetPendingWithdrawalsForTeacher(long teacherId)
    {
        return _withdrawalRepository.GetPendingForTeacher(teacherId);
    }
    public List<WithdrawalSurvey> GetStudentWithdrawals(long studentId)
    {
        return _withdrawalRepository.GetByStudent(studentId);
    }
    public WithdrawalSurvey? GetWithdrawalStatus(long studentId, long courseId)
    {
        return _withdrawalRepository.GetStudentAndCourse(studentId, courseId);
    }
    public class WithdrawalValidationException : Exception
    {
        public WithdrawalValidationException(string message) : base(message) { }
    }
}