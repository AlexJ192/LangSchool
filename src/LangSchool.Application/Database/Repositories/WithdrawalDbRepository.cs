using System.Data;
using LangSchool.Application.Domain;

namespace LangSchool.Application.Database.Repositories;

public class WithdrawalDbRepository : BaseRepository,IWithdrawalRepository
{
    public WithdrawalSurvey? GetStudentAndCourse(long studentId, long courseId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id,student_id,course_id,expectations,met_expectations,unmet_expectations,reason,status,request_date,response_date,teacher_comment FROM withdrawal_requests WHERE student_id= @studentId AND course_id= @courseId";
        AddParameter(command,"@studentId",studentId);
        AddParameter(command,"@courseId",courseId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapToSurvey(reader) : null;
    }
    public WithdrawalSurvey? GetById(long id)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, expectations, met_expectations, unmet_expectations,reason, status, request_date, response_date, teacher_comment FROM withdrawal_requests WHERE id = @id";
        AddParameter(command, "@id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapToSurvey(reader) : null;
    }
    public List<WithdrawalSurvey> GetPendingForTeacher(long teacherId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT wr.id, wr.student_id, wr.course_id, wr.expectations, wr.met_expectations, wr.unmet_expectations, wr.reason, wr.status, wr.request_date, wr.response_date, wr.teacher_comment FROM withdrawal_requests wr JOIN courses c ON wr.course_id = c.id WHERE c.teacher_id = @teacherId AND wr.status = @pendingStatus ORDER BY wr.request_date ASC";
        AddParameter(command, "@teacherId", teacherId);
        AddParameter(command, "@pendingStatus", (int)WithdrawalStatus.Pending);
        var results = new List<WithdrawalSurvey>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapToSurvey(reader));
        }
        return results;
    }
    public List<WithdrawalSurvey> GetByStudent(long studentId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, expectations, met_expectations, unmet_expectations, reason, status, request_date, response_date, teacher_comment FROM withdrawal_requests WHERE student_id = @studentId ORDER BY request_date DESC";
        AddParameter(command, "@studentId", studentId);
        var results = new List<WithdrawalSurvey>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapToSurvey(reader));
        }
        return results;
    }
    public void RequestWithdrawal(WithdrawalSurvey survey)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO withdrawal_requests (student_id, course_id, expectations, met_expectations, unmet_expectations, reason, status, request_date)VALUES (@studentId, @courseId, @expectations, @metExpectations, @unmetExpectations, @withdrawalReason, @status, @requestDate)ON CONFLICT (student_id, course_id) DO UPDATE SET expectations = @expectations,met_expectations = @metExpectations,unmet_expectations = @unmetExpectations,reason = @withdrawalReason,status = @status,request_date = @requestDate,response_date = NULL,teacher_comment = NULL";
        AddParameter(command, "@studentId", survey.StudentId);
        AddParameter(command, "@courseId", survey.CourseId);
        AddParameter(command, "@expectations", survey.Expectations);
        AddParameter(command, "@metExpectations", survey.MetExpectations);
        AddParameter(command, "@unmetExpectations", survey.UnmetExpectations);
        AddParameter(command, "@withdrawalReason", survey.WithdrawalReason);
        AddParameter(command, "@status", (int)survey.Status);
        AddParameter(command, "@requestDate", survey.RequestDate);
        command.ExecuteNonQuery();
    }
    public void UpdateStatus(long id, WithdrawalStatus status, string? teacherComment = null)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE withdrawal_requests SET status = @status, response_date = @responseDate,teacher_comment = @teacherComment WHERE id = @id";
        AddParameter(command, "@id", id);
        AddParameter(command, "@status", (int)status);
        AddParameter(command, "@responseDate", DateTime.Now);
        AddParameter(command, "@teacherComment", teacherComment ?? (object)DBNull.Value);
        command.ExecuteNonQuery();
    }
    public bool HasPendingRequest(long studentId, long courseId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) > 0 FROM withdrawal_requests WHERE student_id = @studentId AND course_id = @courseId AND status = @pendingStatus";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@pendingStatus", (int)WithdrawalStatus.Pending);
        return Convert.ToBoolean(command.ExecuteScalar());
    }
    public bool HasActiveWithdrawal(long studentId, long courseId)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT COUNT(*) > 0 FROM withdrawal_requests WHERE student_id = @studentId AND course_id = @courseId AND status IN (@pendingStatus, @approvedStatus)";
        AddParameter(command, "@studentId", studentId);
        AddParameter(command, "@courseId", courseId);
        AddParameter(command, "@pendingStatus", (int)WithdrawalStatus.Pending);
        AddParameter(command, "@approvedStatus", (int)WithdrawalStatus.Approved);
        return Convert.ToBoolean(command.ExecuteScalar());
    }
    public List<WithdrawalSurvey> GetByCourse(long courseId) {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT id, student_id, course_id, expectations, met_expectations, unmet_expectations,  reason, status, request_date, response_date, teacher_comment FROM withdrawal_requests  WHERE course_id = @courseId ORDER BY request_date DESC";
        AddParameter(command, "@courseId", courseId);
        var results = new List<WithdrawalSurvey>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapToSurvey(reader));
        }
        return results;
    }
    private static WithdrawalSurvey MapToSurvey(IDataRecord reader)
    {
        return WithdrawalSurvey.LoadFromDatabase(
            id: Convert.ToInt64(reader["id"]),
            studentId: Convert.ToInt64(reader["student_id"]),
            courseId: Convert.ToInt64(reader["course_id"]),
            expectations: reader["expectations"].ToString()!,
            metExpectations: reader["met_expectations"].ToString()!,
            unmetExpectations: reader["unmet_expectations"].ToString()!,
            withdrawalReason: reader["reason"].ToString()!,
            status: (WithdrawalStatus)Convert.ToInt32(reader["status"]),
            requestDate: Convert.ToDateTime(reader["request_date"]),
            responseDate: reader["response_date"] == DBNull.Value ? null : Convert.ToDateTime(reader["response_date"]),
            teacherComment: reader["teacher_comment"] == DBNull.Value ? null : reader["teacher_comment"].ToString()
        );
    }
}