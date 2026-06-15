namespace LangSchool.Console.Views;

public class FormBuilder<T> where T : new()
{
    private T? _initialData;
    private readonly HashSet<string> _readOnlyProperties = new();

    public FormBuilder<T> WithInitialData(T data)
    {
        _initialData = data;
        return this;
    }

    public FormBuilder<T> ReadOnly(string propertyName)
    {
        _readOnlyProperties.Add(propertyName);
        return this;
    }

    public T Show()
    {
        var form = new GenericForm<T>(_initialData, _readOnlyProperties);
        return form.Show();
    }
}
