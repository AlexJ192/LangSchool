using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services.DTOs;
using LangSchool.Application.Services.DTOs.Pdf;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Application.Services;

public class PenaltyPointsReportService: IPenaltyPointsReportService
{
    private readonly ICoursePenaltyPointsRepository _penaltyPointsRepository;

    public PenaltyPointsReportService(ICoursePenaltyPointsRepository? penaltyPointsRepository = null)
    {
        _penaltyPointsRepository = penaltyPointsRepository ?? new CoursePenaltyPointsRepository();
    }

    public PenaltyPointsDto GetPenaltyPointsReportData()
    {
        double courseCorrelation = _penaltyPointsRepository.GetCorrelationByCourse();
        double groupedCorrelation = _penaltyPointsRepository.GetCorrelationByGroup();
        var groupedPenaltyPoints = _penaltyPointsRepository.GetPointsByGroup();
        var penaltyPointsData = _penaltyPointsRepository.GetPointsByCourse();
        List<GroupedPenaltyPointsDto> groups = new();
        List<CoursesPenaltyPointsDto> courses = new();
        for (var i = 0; i < 3 && i < groupedPenaltyPoints.Count; i ++)
        {
            groups.AddRange(ToGroupedDto(groupedPenaltyPoints[i]));
        }
        for (var i = 0; i < 3; i ++)
        {
            courses.AddRange(ToCoursesDto(penaltyPointsData[i]));
        }

        return new PenaltyPointsDto
        {
            GroupedCorrelation = groupedCorrelation,
            CourseCorrelation = courseCorrelation,
            GroupedPenaltyPoints = groups,
            PenaltyPointsData = courses
        };
    }

    private GroupedPenaltyPointsDto ToGroupedDto(GroupedPenaltyPoints data)
    {
        return new GroupedPenaltyPointsDto
        {
            PenaltyPoints = data.PenaltyPoints, 
            AverageGrade = data.AverageGrade,
            StudentCount = data.StudentCount,
            GradedEnrollments = data.GradedEnrollments
        };
    }
    
    private CoursesPenaltyPointsDto ToCoursesDto(PenaltyPointsData data)
    {
        return new CoursesPenaltyPointsDto
        {
            CourseId = data.CourseId,
            Language = data.Language,
            TotalPenaltyPoints = data.TotalPenaltyPoints,
            AverageGrade = data.AverageGrade
        };
    }
    
}