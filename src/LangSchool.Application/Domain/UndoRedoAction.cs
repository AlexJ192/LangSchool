namespace LangSchool.Application.Domain;

public class UndoRedoAction
{
    public long Id { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public long EntityId { get; set; }
    public long? OldTeacherId { get; set; }
    public long? NewTeacherId { get; set; }
    public bool IsUndone { get; set; }
    public DateTime Timestamp { get; set; }
    public UndoRedoAction(string actionType, string entityType, long entityId, long? oldTeacherId, long? newTeacherId, bool isUndone, DateTime timestamp)
    {
        ActionType = actionType;
        EntityType = entityType;
        EntityId = entityId;
        OldTeacherId = oldTeacherId;
        NewTeacherId = newTeacherId;
        IsUndone = isUndone;
        Timestamp = timestamp;
    }
    public UndoRedoAction(long id, string actionType, string entityType, long entityId, long? oldTeacherId, long? newTeacherId, bool isUndone, DateTime timestamp)
    {
        Id = id;
        ActionType = actionType;
        EntityType = entityType;
        EntityId = entityId;
        OldTeacherId = oldTeacherId;
        NewTeacherId = newTeacherId;
        IsUndone = isUndone;
        Timestamp = timestamp;
    }
}