namespace LangSchool.Console.Views;

public class FormBuilder<T> where T : new()
{
    private T _initialData;
    private readonly HashSet<string> _readOnlyProperties = new();
    private bool _isEditMode = false;

    public FormBuilder(T initialData)
    {
        _initialData = initialData;
    }

    public FormBuilder<T> EditMode(bool isEditMode = true)
    {
        _isEditMode = isEditMode;
        return this;
    }

    public FormBuilder<T> ReadOnly(string propertyName)
    {
        _readOnlyProperties.Add(propertyName);
        return this;
    }

    public T Show()
    {
        var form = new GenericForm<T>(_initialData, _readOnlyProperties, _isEditMode);
        return form.Show();
    }
}
