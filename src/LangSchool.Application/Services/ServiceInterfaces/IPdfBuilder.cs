namespace LangSchool.Application.Services;

public interface IPdfBuilder<T>
{
    byte[] Build(T data);
}
