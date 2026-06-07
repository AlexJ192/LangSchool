using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamEnrollmentService
{
    private readonly IExamEnrollmentRepository _repository;
    private readonly ExamSessionService _examSessionService;
    private readonly ICourseEnrollmentQueryRepository _courseEnrollmentQueryRepository;

    public ExamEnrollmentService(
        IExamEnrollmentRepository? repository = null,
        ExamSessionService? examSessionService = null,
        ICourseEnrollmentQueryRepository? courseEnrollmentQueryRepository = null)
    {
        _repository = repository ?? new ExamEnrollmentDbRepository();
        _examSessionService = examSessionService ?? new ExamSessionService();
        _courseEnrollmentQueryRepository = courseEnrollmentQueryRepository ?? new CourseEnrollmentQueryRepository();
    }

    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        return _repository.IsStudentEnrolledInExam(studentId, examId);
    }

    public bool HasStudentPassedLanguageLevel(long studentId, string language, LanguageLevel level)
    {
        return _repository.HasStudentPassedLanguageLevel(studentId, language, level);
    }

    public int GetEnrolledCountForExam(long examId)
    {
        return _repository.GetEnrolledCountForExam(examId);
    }

    public void EnrollStudentToExam(long studentId, long examId)
    {
        var studentService = new StudentService();
        var student = studentService.GetById(studentId);

        if (student == null) throw new Exception("Student nije pronađen.");
        if (student.IsBlocked) throw new Exception("Student je blokiran i ne može prijaviti ispite.");

        var exam = _examSessionService.GetById(examId);
        if (_repository.IsExamFull(examId)) throw new Exception("Nema slobodnih mesta na ispitu.");
        if (_repository.IsStudentEnrolledInExam(studentId, examId)) throw new Exception("Već ste prijavljeni na ovaj ispit.");

        var completedCourses = _courseEnrollmentQueryRepository.GetCompletedCourseEnrollments(studentId);
        bool hasCompletedCourse = completedCourses.Any(c => c.Language == exam.Language && c.LanguageLevel >= exam.LanguageLevel);

        if (!hasCompletedCourse) throw new Exception($"Nemate završen kurs za {exam.Language} {exam.LanguageLevel}. Morate prvo završiti kurs.");

        _repository.EnrollStudentToExam(studentId, examId);
    }

    public List<ExamSession> GetAvailableExamsForStudent(long studentId)
    {
        var availableExams = new List<ExamSession>();
        var completedCourses = _courseEnrollmentQueryRepository.GetCompletedCourseEnrollments(studentId);

        foreach (var course in completedCourses)
        {
            var exams = _repository.GetAvailableExamsByLanguageAndLevel(course.Language, course.LanguageLevel.ToString());
            availableExams.AddRange(exams);
        }

        var distinctExams = availableExams.DistinctBy(e => e.Id).ToList();
        var result = new List<ExamSession>();

        foreach (var exam in distinctExams)
        {
            if (!_repository.IsStudentEnrolledInExam(studentId, exam.Id))
            {
                exam.CurrentEnrolled = _repository.GetEnrolledCountForExam(exam.Id);
                result.Add(exam);
            }
        }

        return result;
    }

    public void CancelExamEnrollment(long studentId, long examId)
    {
        if (!CanCancelExamEnrollment(studentId, examId))
            throw new Exception("Ne mozete otkazati ispit! Otkazivanje je moguće samo 2 dana pre ispita");
        _repository.CancelExamEnrollment(studentId, examId);
    }

    public bool CanCancelExamEnrollment(long studentId, long examId)
    {
        return _repository.CanCancelExamEnrollment(studentId, examId);
    }

    public List<ExamSession> GetStudentUpcomingExams(long studentId)
    {
        var allEnrollments = _repository.GetExamEnrollmentsForStudent(studentId);
        var upcomingExams = new List<ExamSession>();

        foreach (var enrollment in allEnrollments)
        {
            if (enrollment.Status == ExamEnrollmentStatus.Accepted)
            {
                var exam = _examSessionService.GetById(enrollment.ExamId);
                if (exam.ExamDateTime > DateTime.Now)
                {
                    upcomingExams.Add(exam);
                }
            }
        }
        return upcomingExams.OrderBy(e => e.ExamDateTime).ToList();
    }

    public bool HasStudentPassedExam(long studentId, string language, LanguageLevel level)
    {
        return _repository.HasStudentPassedExam(studentId, language, level);
    }

    public bool HasStudentFailedThisExam(long studentId, long examId)
    {
        return _repository.HasStudentFailedThisExam(studentId, examId);
    }

    public List<ExamEnrollment> GetExamEnrollmentsForStudent(long studentId)
    {
        return _repository.GetExamEnrollmentsForStudent(studentId);
    }

    public ExamSession GetExamById(long examId)
    {
        return _examSessionService.GetById(examId);
    }

    public int GetGradeForExam(long studentId, long examId)
    {
        return _repository.GetGradeForExam(studentId, examId);
    }

    public Dictionary<ExamSession, List<ExamEnrollment>> GetEnrollmentsForExamsInNextFiveDays(long? teacherId = null)
    {
        DateTime today = DateTime.Today;
        DateTime fiveDaysFromNow = today.AddDays(5);

        List<ExamSession> upcomingExams = _examSessionService.GetAll(teacherId)
            .Where(exam => exam.ExamDateTime >= today &&
                           exam.ExamDateTime <= fiveDaysFromNow &&
                           !exam.IsCancelled())
            .ToList();

        Dictionary<ExamSession, List<ExamEnrollment>> result = new();
        foreach (ExamSession exam in upcomingExams)
        {
            result[exam] = _repository.GetExamEnrollments(exam.Id);
        }

        return result;
    }

    public void ConfirmExam(long examId)
    {
        List<ExamEnrollment> enrollments = _repository.GetExamEnrollments(examId);
        foreach (ExamEnrollment enrollment in enrollments.Where(enrollment => enrollment.IsPending()))
        {
            enrollment.Accept();
            _repository.UpdateExamEnrollment(enrollment);
        }
    }

    public void GradeExam(long examId, IReadOnlyCollection<ExamEnrollmentGrade> grades)
    {
        List<ExamEnrollment> enrollments = _repository.GetExamEnrollments(examId);
        if (grades.Count != enrollments.Count)
        {
            throw new InvalidOperationException("Morate oceniti sve prijavljene studente.");
        }

        Dictionary<long, ExamEnrollmentGrade> gradesByStudentId = grades.ToDictionary(grade => grade.StudentId);
        foreach (ExamEnrollment enrollment in enrollments)
        {
            if (!gradesByStudentId.TryGetValue(enrollment.StudentId, out ExamEnrollmentGrade? grade))
            {
                throw new InvalidOperationException($"Nedostaje ocena za studenta sa ID-jem {enrollment.StudentId}.");
            }

            enrollment.GradeExam(grade);
            _repository.UpdateExamEnrollment(enrollment);
        }
    }
}
