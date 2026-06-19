using LangSchool.Application.Database.Repositories;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;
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
        
        { typeof(ICourseCsvRepository), new CourseCsvRepository() },
        { typeof(ITeacherCsvRepository), new TeacherCsvRepository() },
        { typeof(IUndoRedoActionCsvRepository), new UndoRedoActionCsvRepository() },
        
         { typeof(IClassroomConfigService), new ClassroomConfigService(new CourseCsvRepository()) },
        { typeof(EmailService), new EmailService() },
        { typeof(ICourseQueryService), new CourseQueryService() },
        { typeof(ICourseService), new CourseService(new CourseCsvRepository()) },
        
        { typeof(ICourseEnrollmentService), new CourseEnrollmentService() },
        { typeof(CourseEnrollmentService), new CourseEnrollmentService() },
        { typeof(ICourseClosureService), new CourseClosureService(new CourseCsvRepository()) },
        { typeof(ITeacherService), new TeacherService(new TeacherDbRepository(),new TeacherCsvRepository(),new CourseCsvRepository(),new UndoRedoActionCsvRepository()) },
        { typeof(TeacherService), new TeacherService(new TeacherDbRepository(),new TeacherCsvRepository(),new CourseCsvRepository(),new UndoRedoActionCsvRepository()) },
        { typeof(StudentService), new StudentService() },
        { typeof(ExamSessionService), new ExamSessionService(new CourseCsvRepository()) },
        { typeof(ExamEnrollmentService), new ExamEnrollmentService(new CourseCsvRepository()) },
        { typeof(ExamSessionNotificationService), new ExamSessionNotificationService(new ExamSessionService(new CourseCsvRepository()), new ExamEnrollmentDbRepository()) },
        { typeof(TeacherRatingService), new TeacherRatingService(new TeacherRatingDbRepository(), new CourseDbRepository(), new CourseEnrollmentQueryRepository()) },
        { typeof(CourseRecommendationService), new CourseRecommendationService(new CourseDbRepository()) },
        { typeof(TopStudentsNotificationService), new TopStudentsNotificationService(new StudentPerformanceRepository(), new CourseDbRepository()) },
        { typeof(WithdrawalService), new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(), new StudentDbRepository(), new CourseEnrollmentQueryRepository()) },
        { typeof(CourseQualityReportDataService), new CourseQualityReportDataService(new CourseDbRepository(), new StudentPerformanceRepository(), new TeacherRatingDbRepository(), new WithdrawalDbRepository()) },
        { typeof(CourseService), new CourseService(new CourseCsvRepository()) },
        { typeof(ClassroomConfigService), new ClassroomConfigService(new CourseCsvRepository()) },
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