using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;

namespace LangSchool.Uix.Views;

public partial class CourseWithdrawalRequestsWindow : Window
{
    private readonly WithdrawalService _withdrawalService;
    private readonly long _teacherId;
    private readonly long _courseId;
    private readonly string _courseName;
    private ObservableCollection<WithdrawalRequestItem> _requests;
    public CourseWithdrawalRequestsWindow(WithdrawalService withdrawalService, long teacherId, long courseId, string courseName)
    {
        InitializeComponent();
        _withdrawalService = withdrawalService;
        _teacherId = teacherId;
        _courseId = courseId;
        _courseName = courseName;
        TitleText.Text = $"Zahtevi za odustajanje {courseName}";
        LoadRequests();
    }
    private void LoadRequests()
    {
        var allRequests = _withdrawalService.GetPendingWithdrawalsForTeacher(_teacherId);
        var courseRequests = allRequests.Where(r => r.CourseId == _courseId).ToList();
        var studentRepo = new StudentDbRepository();
        _requests = new ObservableCollection<WithdrawalRequestItem>();
        foreach (var request in courseRequests)
        {
            var student = studentRepo.GetById(request.StudentId);
            var item = new WithdrawalRequestItem
            {
                Id = request.Id,
                StudentName = student != null ? $"{student.Name} {student.Surname}" : "Nepoznat",
                Expectations = request.Expectations,
                MetExpectations = request.MetExpectations,
                UnmetExpectations = request.UnmetExpectations,
                WithdrawalReason = request.WithdrawalReason,
                RequestDate = request.RequestDate,
                Status = request.Status,
                TeacherComment = request.TeacherComment
            };
            _requests.Add(item);
        }
        WithdrawalsList.ItemsSource = _requests;
        EmptyMessage.IsVisible = _requests.Count == 0;
    }
    private void ApproveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long requestId)
        {
            var container = GetParentContainer(btn);
            var commentBox = FindCommentBox(container);
            var comment = commentBox?.Text?.Trim();
            _withdrawalService.ApproveWithdrawal(requestId, _teacherId, comment);
            LoadRequests(); 
        }
    }
    private void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long requestId)
        {
            var container = GetParentContainer(btn);
            var commentBox = FindCommentBox(container);
            var comment = commentBox?.Text?.Trim();
            
            _withdrawalService.RejectWithdrawal(requestId, _teacherId, comment);
            LoadRequests(); 
        }
    }
    private Control? GetParentContainer(Control child)
    {
        var parent = child.Parent;
        while (parent != null && parent is not Border)
        {
            parent = parent.Parent;
        }
        return parent as Border;
    }

    private TextBox? FindCommentBox(Control? container)
    {
        if (container is Border border && border.Child is StackPanel stackPanel)
        {
            foreach (var child in stackPanel.Children)
            {
                if (child is TextBox tb) return tb;
            }
        }
        return null;
    }
    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();
}