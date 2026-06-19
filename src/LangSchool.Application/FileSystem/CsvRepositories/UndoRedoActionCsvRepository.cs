using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

namespace LangSchool.Application.FileSystem.CsvRepositories;

public class UndoRedoActionCsvRepository : IUndoRedoActionCsvRepository
{
    private readonly string _filePath;
    private const string Header = "Id;ActionType;EntityType;EntityId;OldTeacherId;NewTeacherId;IsUndone;Timestamp";

    public UndoRedoActionCsvRepository()
    {
        var projectDirectory = Directory.GetCurrentDirectory();
        var srcDirectory = Path.GetFullPath(Path.Combine(projectDirectory, "..", "..", "..", ".."));
        var dataPath = Path.Combine(srcDirectory, "LangSchool.FileSystem");
        
        if (!Directory.Exists(dataPath))
            Directory.CreateDirectory(dataPath);
        _filePath = Path.Combine(dataPath,"Data", "undo_redo_actions.csv");
        if (!File.Exists(_filePath)) 
            File.WriteAllText(_filePath, Header + Environment.NewLine);
    }
    
    private List<UndoRedoAction> ReadAllFromFile()
    {
        var actions = new List<UndoRedoAction>();
        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(';');
            if (parts.Length < 8) continue;
            var action = new UndoRedoAction(id: Convert.ToInt64(parts[0]), actionType: parts[1], entityType: parts[2], entityId: Convert.ToInt64(parts[3]), Convert.ToInt64(parts[4]), newTeacherId: Convert.ToInt64(parts[5]), isUndone: Convert.ToBoolean(parts[6]), timestamp: DateTime.Parse(parts[7]));
            actions.Add(action);
        }
        return actions;
    }
    
    private void WriteAllToFile(List<UndoRedoAction> actions)
    {
        var lines = new List<string> { Header };
        foreach (var action in actions)
        {
            var line = $"{action.Id};" + $"{action.ActionType};" + $"{action.EntityType};" + $"{action.EntityId};" + $"{action.OldTeacherId};" + $"{action.NewTeacherId};" + $"{action.IsUndone};" + $"{action.Timestamp}";
            lines.Add(line);
        }
        File.WriteAllLines(_filePath, lines);
    }

    public void InsertAction(UndoRedoAction action)
    {
        var actions = ReadAllFromFile();
        var index = actions.FindIndex(a => a.Id == action.Id);
        if (index == -1) 
        {
            long newId = actions.Count > 0 ? actions.Max(a => a.Id) + 1 : 1;
            action.Id = newId;
            actions.Add(action);
        }
        else
        {
            actions[index] = action;
        }
        WriteAllToFile(actions);
    }
}