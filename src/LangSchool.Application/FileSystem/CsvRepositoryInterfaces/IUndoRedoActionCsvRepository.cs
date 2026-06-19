using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface IUndoRedoActionCsvRepository
{
    public void InsertAction(UndoRedoAction action);
}