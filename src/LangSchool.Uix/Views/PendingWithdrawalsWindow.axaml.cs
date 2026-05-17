using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class PendingWithdrawalsWindow : Window
{
    private readonly WithdrawalOverviewViewModel _viewModel;
    private ObservableCollection<WithdrawalItem> _withdrawals;

    public PendingWithdrawalsWindow(long teacherId)
    {
        InitializeComponent();
        var withdrawalService = new WithdrawalService(new WithdrawalDbRepository(), new CourseDbRepository(),
            new StudentDbRepository(), new CourseEnrollmentDbRepository());
        _viewModel = new WithdrawalOverviewViewModel(withdrawalService, teacherId);
        DataContext = _viewModel;
        LoadWithdrawals();
    }

    private void LoadWithdrawals()
    {
        var items = _viewModel.GetWithdrawalItems();
        _withdrawals = new ObservableCollection<WithdrawalItem>(items);
        WithdrawalsList.ItemsSource = _withdrawals;
        EmptyMessage.IsVisible = _withdrawals.Count == 0;
    }

    private void ApproveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long withdrawalId)
        {
            var container = GetParentContainer(btn);
            var commentBox = FindCommentBox(container);
            var comment = commentBox?.Text?.Trim();

            _viewModel.ApproveWithdrawal(withdrawalId, comment);
            LoadWithdrawals();
        }
    }

    private void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is long withdrawalId)
        {
            var container = GetParentContainer(btn);
            var commentBox = FindCommentBox(container);
            var comment = commentBox?.Text?.Trim();

            _viewModel.RejectWithdrawal(withdrawalId, comment);
            LoadWithdrawals();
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
