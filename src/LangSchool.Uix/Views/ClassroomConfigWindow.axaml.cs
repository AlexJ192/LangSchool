using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class ClassroomConfigWindow : Window
{
    private readonly ClassroomConfigViewModel _viewModel;
    public ClassroomConfigWindow(ClassroomConfigViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
      
    }
    private void SaveClassroomCountButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.SaveClassroomCount();
        UserViewModel.ShowStatusMessage(StatusMessage, _viewModel.Message, isError: _viewModel.IsError);
    }
    private void Back_Click(object sender, RoutedEventArgs e) => Close();
}