using System.Reflection;

namespace LangSchool.Console;

public static class ReflectionHelper
{
    public static IReadOnlyList<PropertyInfo> GetPropertiesForDisplay<T>()
    {
        return typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && !ShouldSkipProperty(p))
            .ToList();
    }
    public static string GetPropertyValue<T>(T obj, PropertyInfo property)
    {
        var value = property.GetValue(obj);
        return value?.ToString() ?? "";
    }
    public static bool IsNumericType(PropertyInfo property)
    {
        var type = property.PropertyType;
        return type == typeof(int) || type == typeof(double) || type == typeof(decimal) ||
               type == typeof(float) || type == typeof(long) || type == typeof(short);
    }
    public static bool IsDateTimeType(PropertyInfo property)
    {
        return property.PropertyType == typeof(DateTime) || 
               property.PropertyType == typeof(DateOnly);
    }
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
}
