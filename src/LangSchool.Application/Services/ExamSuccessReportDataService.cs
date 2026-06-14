using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

public class ExamSuccessReportDataService
{
    private readonly IExamSessionDbRepository _sessionsRepository;
    private readonly IExamEnrollmentRepository _enrollmentsRepository;

    public ExamSuccessReportDataService(IExamSessionDbRepository sessionsRepository, IExamEnrollmentRepository enrollmentsRepository)
    {
        _sessionsRepository = sessionsRepository;
        _enrollmentsRepository = enrollmentsRepository;
    }

    public ExamSuccessReportDto GetExamSuccessReportData()
    {
        var validEnrollments = GetValidEnrollmentsFromPastYear();

        if (!validEnrollments.Any())
        {
            return new ExamSuccessReportDto();
        }

        var aggregatedTotals = CalculateLanguageDetails(validEnrollments);
        var hardestCourse = DetermineHardestCourse(aggregatedTotals);
        var passRatesByLevel = CalculatePassRatesByLevel(validEnrollments);
        var finalDistribution = CalculateScoreDistribution(validEnrollments);

        return new ExamSuccessReportDto
        {
            Details = aggregatedTotals,
            HardestCourseLanguage = hardestCourse,
            PassRatesByLevel = passRatesByLevel,
            FinalScoreDistribution = finalDistribution
        };
    }

    private class ValidEnrollmentModel
    {
        public required ExamSession Exam { get; init; }
        public required ExamEnrollment Enrollment { get; init; }
        public double TotalPoints { get; set; }
    }

    private List<ValidEnrollmentModel> GetValidEnrollmentsFromPastYear()
    {
        var oneYearAgo = DateTime.Now.AddYears(-1);

        var finishedExams = _sessionsRepository.GetAllSessions()
            .Where(e => e.IsGraded() && e.ExamDateTime >= oneYearAgo)
            .ToList();

        var examIds = finishedExams.Select(e => e.Id).ToList();

        var enrollmentsByExam = _enrollmentsRepository.GetExamEnrollmentsForExams(examIds)
            .Where(e => e.HasFinished() && e.Grade != null)
            .ToLookup(e => e.ExamId);

        return finishedExams
            .SelectMany(exam => enrollmentsByExam[exam.Id].Select(enrollment => new ValidEnrollmentModel
            {
                Exam = exam,
                Enrollment = enrollment,
            }))
            .ToList();
    }

    private List<ExamSuccessPerLanguageDto> CalculateLanguageDetails(List<ValidEnrollmentModel> enrollments)
    {
        return enrollments
            .GroupBy(x => x.Exam.Language)
            .Select(group =>
            {
                var totalStudents = group.Count();
                var passedStudents = group.Count(x => x.Enrollment.HasPassed());

                return new ExamSuccessPerLanguageDto
                {
                    ExamLanguage = group.Key,
                    TotalStudents = totalStudents,
                    TotalPassedStudents = passedStudents,
                    PassRatePercentage = totalStudents > 0 ? ((double)passedStudents / totalStudents) * 100 : 0,

                    AverageReadingPoints = group.Average(x => x.Enrollment.Grade.ReadingExamPoints),
                    AverageWritingPoints = group.Average(x => x.Enrollment.Grade.WritingExamPoints),
                    AverageListeningPoints = group.Average(x => x.Enrollment.Grade.ListeningExamPoints),
                    AverageOralPoints = group.Average(x => x.Enrollment.Grade.OralExamPoints),
                    AverageTotalPoints = group.Average(x => x.TotalPoints)
                };
            })
            .ToList();
    }

    private string DetermineHardestCourse(List<ExamSuccessPerLanguageDto> aggregatedTotals)
    {
        return aggregatedTotals
            .OrderBy(x => x.AverageTotalPoints)
            .FirstOrDefault()?.ExamLanguage ?? "N/A";
    }

    private List<LevelPassRateDto> CalculatePassRatesByLevel(List<ValidEnrollmentModel> enrollments)
    {
        return enrollments
            .GroupBy(x => new { x.Exam.Language, x.Exam.LanguageLevel })
            .Select(group => new LevelPassRateDto
            {
                Language = group.Key.Language,
                Level = group.Key.LanguageLevel.ToString(),
                PassRatePercentage = ((double)group.Count(x => x.Enrollment.HasPassed()) / group.Count()) * 100
            })
            .OrderBy(x => x.Language).ThenBy(x => x.Level)
            .ToList();
    }

    private List<ScoreDistributionDto> CalculateScoreDistribution(List<ValidEnrollmentModel> enrollments)
    {
        var distribution = enrollments
            .GroupBy(x => x.TotalPoints switch
            {
                <= 50 => "0–50",
                <= 100 => "51–100",
                <= 150 => "101–150",
                _ => "151–210"
            })
            .Select(group => new ScoreDistributionDto
            {
                Interval = group.Key,
                StudentCount = group.Count()
            })
            .ToList();

        var staticIntervals = new[] { "0–50", "51–100", "101–150", "151–210" };

        return staticIntervals
            .Select(interval => new ScoreDistributionDto
            {
                Interval = interval,
                StudentCount = distribution.FirstOrDefault(d => d.Interval == interval)?.StudentCount ?? 0
            })
            .ToList();
    }
}
