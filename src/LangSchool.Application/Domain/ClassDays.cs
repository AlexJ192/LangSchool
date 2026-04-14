namespace LangSchool.Application.Domain;

//Bitmask represents which days of the week a course is being held
//In database multiple days will be added in the following way Wednesday|Friday will be 20
[Flags]
public enum ClassDays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64
}