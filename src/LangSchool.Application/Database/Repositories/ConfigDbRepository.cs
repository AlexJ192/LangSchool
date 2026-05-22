using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class ConfigDbRepository : BaseRepository, IConfigRepository
{
    public DateTime? GetLastPenaltyReductionDate()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT monthly_penalty_last_run FROM config LIMIT 1";
        object? result = command.ExecuteScalar();
        if (result == null || result == DBNull.Value) return null;
        return ConvertToDate(result);
    }
    public void UpdateLastPenaltyReductionDate(DateTime date)
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE config SET monthly_penalty_last_run = @date";
        AddParameter(command, "date", date);
        command.ExecuteNonQuery();
    }
    public List<Domain.CourseEnrollment> AutoAcceptPendingEnrollments()
    {
        List<Domain.CourseEnrollment> results = GetToBeAcceptedEnrollments();
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"
        UPDATE course_enrollments ce
        SET status = @acceptedStatus
        FROM courses c
        WHERE ce.course_id = c.id
            AND ce.status = @pendingStatus
            AND ce.is_deleted = false
            AND c.start_date <= CURRENT_DATE + INTERVAL '7 days';
        ";

        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);

        command.ExecuteNonQuery();
        return results;
    }
    
    private List<Domain.CourseEnrollment> GetToBeAcceptedEnrollments()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();

        command.CommandText = @"
        SELECT DISTINCT student_id, course_id
        FROM course_enrollments ce JOIN courses c ON ce.course_id = c.id
        WHERE ce.course_id = c.id
            AND ce.status = @pendingStatus
            AND ce.is_deleted = false
            AND c.start_date <= CURRENT_DATE + INTERVAL '7 days';
        ";

        AddParameter(command, "@acceptedStatus", (int)CourseEnrollmentStatus.Accepted);
        AddParameter(command, "@pendingStatus", (int)CourseEnrollmentStatus.Pending);

        using IDataReader reader = command.ExecuteReader();

        List<Domain.CourseEnrollment> result = new();

        while (reader.Read())
        {
            result.Add(new Domain.CourseEnrollment
            {
                StudentId = Convert.ToInt64(reader["student_id"]),
                CourseId = Convert.ToInt64(reader["course_id"]),
                Status = CourseEnrollmentStatus.Pending
            });
        }

        return result;
    }
    public void UpdateStatusAutomatically()
    {
        using IDbConnection connection = CreateConnection();
        using IDbCommand command = connection.CreateCommand();
        
        command.CommandText = @"
            UPDATE courses
            SET status =
                CASE
                    WHEN status = @finishedStatus THEN @finishedStatus
                    WHEN CURRENT_DATE < start_date THEN @scheduledStatus
                    WHEN CURRENT_DATE >= start_date
                         AND CURRENT_DATE < start_date + (duration_in_weeks * 7)
                        THEN @activeStatus
                    ELSE @closingStatus
                END
            WHERE status <> @cancelledStatus;
        ";

        AddParameter(command, "@scheduledStatus", (int)CourseStatus.Scheduled);
        AddParameter(command, "@activeStatus", (int)CourseStatus.Active);
        AddParameter(command, "@closingStatus", (int)CourseStatus.Closing);
        AddParameter(command, "@cancelledStatus", (int)CourseStatus.Cancelled);
        AddParameter(command, "@finishedStatus", (int)CourseStatus.Finished);

        command.ExecuteNonQuery();
    }
}