using LangSchool.Application.Services;
using LangSchool.Application.Services.ServiceInterfaces;

namespace LangSchool.Uix.ViewModels;

public class ClassroomConfigViewModel : BaseViewModel
{
    private readonly IClassroomConfigService _classroomService;
    private int _classroomCount;
    public int ClassroomCount
    {
        get => _classroomCount;
        set => SetProperty(ref _classroomCount, value);
    }
    public string Message { get; private set; } = string.Empty;
    public bool IsError { get; private set; }
    public bool HasMessage => !string.IsNullOrEmpty(Message);
    
    public ClassroomConfigViewModel(IClassroomConfigService classroomService)
    {
        _classroomService = classroomService;
        LoadCurrentClassroomCount();
    }
    private void LoadCurrentClassroomCount()
    {
        ClassroomCount = _classroomService.GetClassroomCount();
    }
    public void SaveClassroomCount()
    {
        try
        {
            _classroomService.UpdateClassroomCount(ClassroomCount);
            Message = "Broj učionica je uspešno ažuriran";
            IsError = false;
        }
        catch (CourseValidator.CourseValidationException ex)
        {
            Message = ex.Message;
            IsError = true;
        }
    }
}