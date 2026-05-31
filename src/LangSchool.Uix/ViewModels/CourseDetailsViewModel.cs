using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseDetailsViewModel : BaseViewModel
{
    private readonly ICourseService _courseService;
    private readonly StudentService _studentService;
    private readonly CourseEnrollmentService _enrollmentService;
    private readonly EmailService _emailService;
    private readonly long _teacherId;
    public CourseDisplayDto Course { get; }
    public ObservableCollection<CourseEnrollmentViewModel> Students { get; } = new();
    public CourseEnrollmentViewModel? SelectedStudent { get; set; }
    public bool CanBeUpdated => Course.CanBeUpdated;
    public bool CanPenalize => Course.Status != CourseStatus.Finished;
    public long GetTeacherId() => _teacherId;
    public ICourseService GetCourseService() => _courseService;
    public StudentService GetStudentService() => _studentService;
    public CourseEnrollmentService GetEnrollmentService() => _enrollmentService;
    public EmailService GetEmailService() => _emailService;
    public CourseDetailsViewModel(
        ICourseService courseService,
        StudentService studentService,
        CourseEnrollmentService enrollmentService,
        EmailService emailService,
        CourseDisplayDto course,
        long teacherId)
    {
        _courseService = courseService;
        _studentService = studentService;
        _enrollmentService = enrollmentService;
        _emailService = emailService;
        _teacherId = teacherId;
        Course = course;
    }
    public void LoadStudents()
    {
        Students.Clear();
        var students =  _enrollmentService.GetCourseEnrolledStudents(Course.Id);
        
        foreach (var student in students)
        {
            var enrollment =  _enrollmentService.GetEnrollment(student.Id, Course.Id);
            if (enrollment?.Status == CourseEnrollmentStatus.Deleted ||
                enrollment?.Status == CourseEnrollmentStatus.Withdrawn)
                continue;
                
            Students.Add(new CourseEnrollmentViewModel(student, enrollment));
        }
    }
    public void AcceptStudent(long studentId)
    {
        _courseService.AcceptStudentToCourse(_teacherId, studentId, Course.Id);
        LoadStudents();
        _emailService.SendAcceptedEnrollmentMessage(_teacherId, studentId, Course.Id);
    }
    
    public void RejectStudent(long studentId, string reason)
    {
        _courseService.RejectStudentFromCourse(_teacherId, studentId, Course.Id, reason);
         LoadStudents();
         _emailService.SendDeclinedEnrollmentMessage(_teacherId, studentId, Course.Id, reason);
    }
    
    public void PenalizeStudent(long studentId, string reason)
    {
         _studentService.PenalizeStudent(studentId);
         _emailService.SendPenalizedMessage(_teacherId, studentId, Course.Id, reason);
         LoadStudents();
    }
    
}