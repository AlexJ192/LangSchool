using System.Collections.ObjectModel;
using LangSchool.Application.Services;

namespace LangSchool.Uix.ViewModels;

public class ExamSessionNotifierViewModel : BaseViewModel
{
    private readonly ExamSessionService _examSessionService;

    public ObservableCollection<ExamSessionViewModel> Sessions { get; } = [];

    public ExamSessionNotifierViewModel(ExamSessionService examSessionService)
    {
        _examSessionService = examSessionService;
    }

    public void LoadSessions()
    {
        Sessions.Clear();
        foreach (var session in _examSessionService.GetAll().OrderByDescending(session => session.ExamDateTime))
        {
            Sessions.Add(new ExamSessionViewModel(session, showActions: false));
        }
    }
}
