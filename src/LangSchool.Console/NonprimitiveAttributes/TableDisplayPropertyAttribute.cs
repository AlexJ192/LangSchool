namespace LangSchool.Console.NonprimitiveAttributes;

[AttributeUsage(AttributeTargets.Property)]
public class TableDisplayPropertyAttribute : Attribute
{
    public string PropertyName { get;  set; }

    public TableDisplayPropertyAttribute(string propertyName)
    {
        PropertyName = propertyName;
    }
}