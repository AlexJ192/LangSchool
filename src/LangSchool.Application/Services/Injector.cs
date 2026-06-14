using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class Injector
{
    private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
    {
        { typeof(IConfigRepository), new ConfigDbRepository() },
        { typeof(ICourseRepository), new CourseDbRepository() },
        { typeof(ICourseEnrollmentRepository), new CourseEnrollmentDbRepository() },
        { typeof(ICourseEnrollmentQueryRepository), new CourseEnrollmentQueryRepository() },
        { typeof(IGradingRepository), new GradingRepository() },
        { typeof(IStudentPerformanceRepository), new StudentPerformanceRepository() },
        { typeof(IExamSessionDbRepository), new ExamSessionDbRepository() },
        { typeof(IExamEnrollmentRepository), new ExamEnrollmentDbRepository() },
        { typeof(IStudentRepository), new StudentDbRepository() },
        { typeof(ITeacherRepository), new TeacherDbRepository() },
        { typeof(ITeacherRatingRepository), new TeacherRatingDbRepository() },
        { typeof(IUserRepository), new UserDbRepository() },
        { typeof(IWithdrawalRepository), new WithdrawalDbRepository() },
        { typeof(WithdrawalDbRepository), new WithdrawalDbRepository() },
        { typeof(TeacherRatingDbRepository), new TeacherRatingDbRepository() },
        { typeof(CourseDbRepository), new CourseDbRepository() },
        
         { typeof(IClassroomConfigService), new ClassroomConfigService() },
        { typeof(EmailService), new EmailService() },
        { typeof(ICourseQueryService), new CourseQueryService() },
        { typeof(ICourseService), new CourseService() },
        { typeof(ICourseEnrollmentService), new CourseEnrollmentService() },
        { typeof(CourseEnrollmentService), new CourseEnrollmentService() },
        { typeof(ICourseClosureService), new CourseClosureService() },
        { typeof(ITeacherService), new TeacherService(new TeacherDbRepository()) },
        {typeof(TeacherService), new TeacherService(new TeacherDbRepository()) },
        { typeof(StudentService), new StudentService() },
        { typeof(ExamSessionService), new ExamSessionService() },
        { typeof(ExamEnrollmentService), new ExamEnrollmentService() },
        { typeof(ExamSessionNotificationService), new ExamSessionNotificationService(new ExamSessionService(), new ExamEnrollmentDbRepository()) },
        { typeof(TeacherRatingService), new TeacherRatingService(new TeacherRatingDbRepository(), new CourseDbRepository(), new CourseEnrollmentQueryRepository()) },
        { typeof(CourseRecommendationService), new CourseRecommendationService(new CourseDbRepository()) },
        { typeof(TopStudentsNotificationService), new TopStudentsNotificationService(new StudentPerformanceRepository(), new CourseDbRepository()) },
        { typeof(WithdrawalService), new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentQueryRepository()) },
        { typeof(CourseQualityReportDataService), new CourseQualityReportDataService(new CourseDbRepository(), new StudentPerformanceRepository(), new TeacherRatingDbRepository(), new WithdrawalDbRepository()) }
    };

    public static T CreateInstance<T>()
    {
        Type type = typeof(T);

        if (_implementations.ContainsKey(type))
        {
            return (T)_implementations[type];
        }

        throw new ArgumentException($"No implementation found for type {type}");
    }
}