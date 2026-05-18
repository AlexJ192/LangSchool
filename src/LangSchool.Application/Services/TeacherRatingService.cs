using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class TeacherRatingService
{
    private readonly ITeacherRatingRepository _ratingRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseEnrollmentRepository _courseEnrollmentRepository;
    public TeacherRatingService(ITeacherRatingRepository ratingRepository, ICourseRepository courseRepository, ICourseEnrollmentRepository courseEnrollmentRepository)
    {
        _ratingRepository = ratingRepository;
        _courseRepository = courseRepository;
        _courseEnrollmentRepository = courseEnrollmentRepository;
    }
    public bool CanRateCourse(long studentId, long courseId)
    {
        var course = _courseRepository.GetById(courseId);
        if (course == null || course.Status != CourseStatus.Finished) return false;
        var enrollmentStatus = _courseEnrollmentRepository.GetEnrollmentStatus(studentId, courseId);
        if (enrollmentStatus != EnrollmentStatus.Accepted && enrollmentStatus != EnrollmentStatus.Completed) return false;
        return !_ratingRepository.HasRated(studentId, courseId);
    }
    public void RateTeacher(long studentId, long courseId, int rating)
    {
        if (!CanRateCourse(studentId, courseId)) throw new InvalidOperationException("Ne možete oceniti ovaj kurs. Proverite da li je kurs završen i da ga niste već ocenili.");
        var course = _courseRepository.GetById(courseId);
        if (course == null) throw new InvalidOperationException("Kurs nije pronađen.");
        var ratingEntity = TeacherRating.CreateNew(studentId, courseId, course.TeacherId, rating);
        _ratingRepository.AddRating(ratingEntity);
    }
    public double GetTeacherAverageRating(long teacherId)
    {
        return _ratingRepository.GetAverageRatingForTeacher(teacherId);
    }
    public bool HasRated(long studentId, long courseId)
    {
        return _ratingRepository.HasRated(studentId, courseId);
    }
}