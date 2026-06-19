using LangSchool.Application.Domain;

namespace LangSchool.Application.FileSystem.CsvRepositoryInterfaces;

public interface IUndoRedoActionCsvRepository
{
    void InsertAction(UndoRedoAction action);
}