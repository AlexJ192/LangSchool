using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class ExamEnrollmentService
{
    private readonly IExamEnrollmentRepository _repository;
    private readonly ExamSessionService _examSessionService;
    private readonly CourseEnrollmentDbRepository _courseEnrollmentRepository;

    public ExamEnrollmentService(IExamEnrollmentRepository repository, ExamSessionService? examSessionService = null)
    {
        _repository = repository;
        _examSessionService = examSessionService ?? new ExamSessionService();
    }
    
    public ExamEnrollmentService()
    {
        _repository = new ExamEnrollmentDbRepository();
        _examSessionService = new ExamSessionService();
        _courseEnrollmentRepository = new CourseEnrollmentDbRepository();
    }
    
    public bool IsStudentEnrolledInExam(long studentId, long examId)
    {
        return _repository.IsStudentEnrolledInExam(studentId, examId);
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
        
        var courseEnrollmentRepository = new CourseEnrollmentDbRepository();
        var completedCourses = courseEnrollmentRepository.GetCompletedCourseEnrollments(studentId);
        bool hasCompletedCourse = completedCourses.Any(c => c.Language == exam.Language && c.LanguageLevel == exam.LanguageLevel);
        
        if (!hasCompletedCourse) throw new Exception($"Nemate završen kurs za {exam.Language} {exam.LanguageLevel}. Morate prvo završiti kurs.");
        
        _repository.EnrollStudentToExam(studentId, examId);
    }
    
    public List<ExamSession> GetAvailableExamsForStudent(long studentId)
    {
        var availableExams = new List<ExamSession>();
        var completedCourses = _courseEnrollmentRepository.GetCompletedCourseEnrollments(studentId);
    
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
}