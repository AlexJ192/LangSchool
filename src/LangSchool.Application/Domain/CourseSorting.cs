namespace LangSchool.Application.Domain;
public enum CourseSortField {
    Language,
    LanguageLevel,
    StartDate,
    DurationInWeeks,
    ClassDays,
    Status,
    IsOnline,
    TeacherName,
    MaxStudents
}
public enum SortDirection {
    Ascending,
    Descending
}
public class CourseSorting {
    public CourseSortField Field { get; set; }
    public SortDirection Direction { get; set; }

    public CourseSorting(CourseSortField field, SortDirection direction = SortDirection.Ascending) {
        Field = field;
        Direction = direction;
    }
    public CourseSorting Toggle() {
        Direction = Direction == SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;
        return this;
    }
}