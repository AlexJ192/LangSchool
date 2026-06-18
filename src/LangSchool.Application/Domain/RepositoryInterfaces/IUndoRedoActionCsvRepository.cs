namespace LangSchool.Application.Domain.RepositoryInterfaces;

public interface IUndoRedoActionCsvRepository
{
    void InsertAction(UndoRedoAction action);
}