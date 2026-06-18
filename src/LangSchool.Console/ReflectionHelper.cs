using System.Reflection;
using LangSchool.Console.NonprimitiveAttributes;

namespace LangSchool.Console;

public static class ReflectionHelper
{
    public static IReadOnlyList<PropertyInfo> GetPropertiesForDisplay<T>()
    {
        return typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && !ShouldSkipProperty(p))
            .ToList();
    }
    public static IReadOnlyList<PropertyInfo> GetPropertiesForInput<T>()
    {
        return typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite && (p.Name == "Password" || !ShouldSkipProperty(p)))
            .ToList();
    }
    public static string GetPropertyValue<T>(T obj, PropertyInfo property)
    {
        var value = property.GetValue(obj);
        if (value == null) return "";
        if (!IsComplexType(property)) return value.ToString()!;
        return GetComplexDisplayValue(value, property);
    }
    public static bool IsNumericType(PropertyInfo property)
    {
        var type = property.PropertyType;
        return type == typeof(int) || type == typeof(double) || type == typeof(decimal) || type == typeof(float) || type == typeof(long) || type == typeof(short);
    }
    public static bool IsDateTimeType(PropertyInfo property) => property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateOnly);

    private static bool ShouldSkipProperty(PropertyInfo property)
    {
        var skipNames = new HashSet<string>
        {
            "ClassDaysValue",
            "CanBeUpdated",
            "CurrentEnrollments",
            "AvailableSpots",
            "TeacherInfo",
            "BackgroundColor",
            "EnrollmentStatus",
            "CanRequestEnrollment",
            "CanCancelRequest",
            "EnrollmentButtonText",
            "EnrollmentButtonEnabled",
            "CanRequestWithdrawal",
            "HasPendingWithdrawal",
            "CanRateTeacher",
            "CanGetRecommendations",
            "HasTeacher",
            "CreatedByDirector",
            "Role",
            "Password",
            "IsDeleted"
        };
        return skipNames.Contains(property.Name);
    }
    public static bool IsComplexType(PropertyInfo property)
    {
        var type = property.PropertyType;
        return type.IsClass && type != typeof(string) && !type.IsValueType;
    }
    public static string GetComplexDisplayValue(object? obj, PropertyInfo propertyWithAttribute)
    {
        if (obj == null) return "";
        var attr = propertyWithAttribute.GetCustomAttribute<TableDisplayPropertyAttribute>();
        if (attr != null)
        {
            var propToShow = obj.GetType().GetProperty(attr.PropertyName);
            if (propToShow != null)
            {
                var value = propToShow.GetValue(obj);
                if (value != null) return value.ToString()!;
            }
        }
        var nameProp = obj.GetType().GetProperty("Name");
        if (nameProp != null)
        {
            var nameValue = nameProp.GetValue(obj);
            if (nameValue != null) return nameValue.ToString()!;
        }
        var fullNameProp = obj.GetType().GetProperty("FullName");
        if (fullNameProp != null)
        {
            var fullNameValue = fullNameProp.GetValue(obj);
            if (fullNameValue != null) return fullNameValue.ToString()!;
        }
        var idProp = obj.GetType().GetProperty("Id");
        if (idProp != null)
        {
            var idValue = idProp.GetValue(obj);
            if (idValue != null) return $"ID: {idValue}";
        }
        return $"[{obj.GetType().Name}]";
    }
}
