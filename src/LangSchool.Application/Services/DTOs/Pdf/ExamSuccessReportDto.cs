public class ExamSuccessReportDto
{
    public List<ExamSuccessPerLanguageDto> Details { get; set; } = new();
    public string HardestCourseLanguage { get; set; } = string.Empty;
    public List<LevelPassRateDto> PassRatesByLevel { get; set; } = new();
    public List<ScoreDistributionDto> FinalScoreDistribution { get; set; } = new();

    public String ToJson()
    {
        return System.Text.Json.JsonSerializer.Serialize(this, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}

public class ExamSuccessPerLanguageDto
{
    public string ExamLanguage { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int TotalPassedStudents { get; set; }
    public double PassRatePercentage { get; set; }

    public double AverageReadingPoints { get; set; }
    public double AverageWritingPoints { get; set; }
    public double AverageListeningPoints { get; set; }
    public double AverageOralPoints { get; set; }

    public double AverageTotalPoints { get; set; }
}

public class LevelPassRateDto
{
    public string Language { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public double PassRatePercentage { get; set; }
}

public class ScoreDistributionDto
{
    public string Interval { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}
