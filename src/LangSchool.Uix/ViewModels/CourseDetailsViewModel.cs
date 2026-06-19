using System.Collections.ObjectModel;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class CourseDetailsViewModel : CourseBaseViewModel
{
    private readonly long _teacherId;
    public CourseDisplayDto Course { get; }
    public ObservableCollection<CourseEnrollmentViewModel> Students { get; } = new();
    public CourseEnrollmentViewModel? SelectedStudent { get; set; }
    public bool CanBeUpdated => Course.CanBeUpdated;
    public bool CanPenalize => Course.Status != CourseStatus.Finished;
    private readonly ICourseEnrollmentService _courseEnrollmentService;
    public CourseDetailsViewModel(ICourseService courseService, ITeacherService teacherService, StudentService studentService, ICourseEnrollmentService enrollmentService, EmailService emailService, CourseDisplayDto course, long teacherId,ICourseEnrollmentService courseEnrollmentService) : base(courseService, teacherService, studentService, enrollmentService, emailService, teacherId) {
        _teacherId = teacherId;
        Course = course;
        _courseEnrollmentService = courseEnrollmentService;
    }
    public void LoadStudents() {
        Students.Clear();
        var students = _enrollmentService.GetCourseEnrolledStudents(Course.Id);
        foreach (var student in students)
        {
            var enrollment = _enrollmentService.GetEnrollment(student.Id, Course.Id);
            if (enrollment?.Status == CourseEnrollmentStatus.Deleted || enrollment?.Status == CourseEnrollmentStatus.Withdrawn) continue;
            Students.Add(new CourseEnrollmentViewModel(student, enrollment));
        }
    }
    public void AcceptStudent(long studentId) {
        _courseEnrollmentService.AcceptStudentToCourse(_teacherId, studentId, Course.Id);
        LoadStudents();
        _emailService.SendAcceptedEnrollmentMessage(_teacherId, studentId, Course.Id);
    }
    public void RejectStudent(long studentId, string reason) {
        _courseEnrollmentService.RejectStudentFromCourse(_teacherId, studentId, Course.Id, reason);
        LoadStudents();
        _emailService.SendDeclinedEnrollmentMessage(_teacherId, studentId, Course.Id, reason);
    }
    public void PenalizeStudent(long studentId, string reason) {
        _studentService.PenalizeStudent(studentId, Course.Id);
        _emailService.SendPenalizedMessage(_teacherId, studentId, Course.Id, reason);
        LoadStudents();
    }
}