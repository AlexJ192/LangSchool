using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels; 

namespace LangSchool.Uix.Views;

public partial class MyExamsEnrollmentWindow : Window
{
    private readonly MyExamsEnrollmentViewModel _viewModel;
    
    public MyExamsEnrollmentWindow(long studentId)
    {
        InitializeComponent();
        var examEnrollmentService = new ExamEnrollmentService(new CourseCsvRepository());
        _viewModel = new MyExamsEnrollmentViewModel(studentId, examEnrollmentService);
        DataContext = _viewModel;
        ExamsGrid.SelectionChanged += ExamsGrid_SelectionChanged;
        this.Opened += async (_, _) => await LoadData();
    }
    
    private void ExamsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        CancelButton.IsEnabled = _viewModel.SelectedExam != null && _viewModel.CanCancelExam;
    }
    
    private async Task LoadData() {
        try {
            await _viewModel.LoadData();
            ClearSelection();
            if (_viewModel.HasUpcomingExams) {
                UserViewModel.ShowStatusMessage(StatusMessage,"Trenutno nemate prijavljenih ispita.", false);
            }
        }
        catch (Exception ex) { UserViewModel.ShowStatusMessage(StatusMessage,ex.Message, true); }
    }
    private void ClearSelection() {
        _viewModel.ClearSelection();
        CancelButton.IsEnabled = false;
    }
    
    private async void CancelEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedExam == null) {
            UserViewModel.ShowStatusMessage(StatusMessage,"Izaberite ispit koji želite da otkažete!", true);
            return;
        }
        if (!_viewModel.CanCancelExam) {
            UserViewModel.ShowStatusMessage(StatusMessage, "Ne možete otkazati ispit! Otkazivanje je moguće samo 2 dana pre ispita.", true);
            return;
        }
        try 
        { 
            await _viewModel.CancelExam();
            UserViewModel.ShowStatusMessage(StatusMessage,"Uspešno ste otkazali prijavu na ispit.", false); 
            await LoadData();
            ClearSelection();
        }
        catch (Exception ex) 
        { 
            UserViewModel.ShowStatusMessage(StatusMessage,ex.Message, true);
        }
    }
    
    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}