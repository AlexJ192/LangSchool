using LangSchool.Application.Domain;

namespace LangSchool.Uix.ViewModels;

public class CourseEnrollmentViewModel  : BaseViewModel
{
    public CourseEnrollmentViewModel(Student student, CourseEnrollment enrollment)
    {
        StudentId = student.Id;
        StudentName = $"{student.Name} {student.Surname}";
        StudentEmail = student.EmailAddress;
        Status = enrollment.Status;
        Grade = enrollment.Grade;
    }
    public long StudentId { get; }
    public string StudentName { get; }
    public string StudentEmail { get; }
    public CourseEnrollmentStatus Status { get; }
    public string StatusDisplay => Status switch
    {
        CourseEnrollmentStatus.Pending => "Na čekanju",
        CourseEnrollmentStatus.Accepted => "Prihvaćen",
        CourseEnrollmentStatus.Rejected => "Odbijen",
        CourseEnrollmentStatus.Withdrawn => "Otkazan",
        CourseEnrollmentStatus.Completed => "Završio",
        _ => "Nepoznato"
    };
    public int Grade { get; }
    public string GradeDisplay => Grade == 0 ? "Nije ocenjen" : Grade.ToString();
    
}