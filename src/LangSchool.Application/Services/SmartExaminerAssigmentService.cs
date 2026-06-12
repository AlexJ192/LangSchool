using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Services;

public class SmartExaminerAssignmentService
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IExamSessionDbRepository _examSessionRepository;
    private readonly ITeacherRatingRepository _teacherRatingRepository;

    public SmartExaminerAssignmentService(ITeacherRepository? teacherRepository = null, IExamSessionDbRepository? examSessionRepository = null, ITeacherRatingRepository? teacherRatingRepository = null) {
        _teacherRepository = teacherRepository ?? new TeacherDbRepository();
        _examSessionRepository = examSessionRepository ?? new ExamSessionDbRepository();
        _teacherRatingRepository = teacherRatingRepository ?? new TeacherRatingDbRepository();
    }
    public Teacher? FindBestExaminer(string language, LanguageLevel languageLevel, DateTime examDateTime) {
        var allTeachers = _teacherRepository.GetAllTeachers();
        var qualifiedTeachers = new List<(Teacher Teacher, int LevelScore, double AverageRating)>();
        foreach (var teacher in allTeachers) {
            if (!CanExamine(teacher, language, languageLevel)) continue;
            if (HasOverlap(teacher.Id, examDateTime)) continue;
            int levelScore = GetLevelScore(teacher, languageLevel);
            double averageRating = _teacherRatingRepository.GetAverageRatingForTeacher(teacher.Id);
            qualifiedTeachers.Add((teacher, levelScore, averageRating));
        }
        if (!qualifiedTeachers.Any()) return null;
        var best = qualifiedTeachers.OrderByDescending(t => t.LevelScore).ThenByDescending(t => t.AverageRating).First();
        return best.Teacher;
    }
    private bool CanExamine(Teacher teacher, string language, LanguageLevel requiredLevel) {
        var languages = teacher.Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = teacher.LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        for (int i = 0; i < languages.Count && i < levels.Count; i++) {
            if (languages[i].Equals(language, StringComparison.OrdinalIgnoreCase)) {
                if (IsLevelSufficient(levels[i], requiredLevel.ToString())) return true;
            }
        }
        return false;
    }
    private bool IsLevelSufficient(string teacherLevel, string requiredLevel) {
        var levels = new[] { "A1", "A2", "B1", "B2", "C1", "C2" };
        int teacherIndex = Array.IndexOf(levels, teacherLevel);
        int requiredIndex = Array.IndexOf(levels, requiredLevel);
        return teacherIndex >= requiredIndex;
    }
    private int GetLevelScore(Teacher teacher, LanguageLevel requiredLevel) {
        var languages = teacher.Language?.Split(',').Select(l => l.Trim()).ToList() ?? new List<string>();
        var levels = teacher.LanguageLevel?.Split(',').Select(l => l.Trim().ToUpper()).ToList() ?? new List<string>();
        var requiredStr = requiredLevel.ToString();
        var levelValues = new Dictionary<string, int> { { "A1", 1 }, { "A2", 2 }, { "B1", 3 }, { "B2", 4 }, { "C1", 5 }, { "C2", 6 } };
        int maxScore = 0;
        for (int i = 0; i < languages.Count && i < levels.Count; i++) {
            if (languages[i].Equals(teacher.Language?.Split(',')[0]?.Trim(), StringComparison.OrdinalIgnoreCase)) {
                if (levelValues.TryGetValue(levels[i], out int score)) {
                    int requiredVal = levelValues[requiredStr];
                    maxScore = Math.Max(maxScore, score - requiredVal + 1);
                }
            }
        }
        return maxScore;
    }
    private bool HasOverlap(long teacherId, DateTime examDateTime) {
        var teacherExams = _examSessionRepository.GetByTeacherId(teacherId);
        var examEnd = examDateTime.Add(ExamSession.DURATION);
        return teacherExams.Any(exam => !exam.IsCancelled() && exam.ExamDateTime < examEnd && exam.ExamDateTime.Add(ExamSession.DURATION) > examDateTime);
    }
}