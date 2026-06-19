using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels; 

namespace LangSchool.Uix.Views;

public partial class ExamEnrollmentWindow : Window
{
    private readonly ExamEnrollmentViewModel _viewModel;
    public ExamEnrollmentWindow(long studentId)
    {
        InitializeComponent();
        var examEnrollmentService = new ExamEnrollmentService(new CourseCsvRepository());
        _viewModel = new ExamEnrollmentViewModel(studentId, examEnrollmentService);
        DataContext = _viewModel;
        ExamsGrid.SelectionChanged += ExamsGrid_SelectionChanged;
        this.Opened += async (_, _) => await LoadData();
    }
    private void ExamsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        EnrollButton.IsEnabled = _viewModel.SelectedExam != null;
    }
    private async Task LoadData() {
        try {
            await _viewModel.LoadData();
            ClearSelection();
            if (!_viewModel.HasAvailableExams)
            {
                UserViewModel.ShowStatusMessage(StatusMessage, "Trenutno nema dostupnih ispita.", false);
            }
        }
        catch (Exception ex) {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, true);
        }
    }
    
    private void ClearSelection()
    {
        _viewModel.ClearSelection();
        EnrollButton.IsEnabled = false;
        
    }
    
    private async void EnrollButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedExam == null) {
            UserViewModel.ShowStatusMessage(StatusMessage,"Izaberite ispit iz tabele!", true);
            return; }

        if (_viewModel.HasPassedExam) {
            UserViewModel.ShowStatusMessage(StatusMessage,"Već ste položili ispit za ovaj jezik i nivo. Ne možete ga opet polagati!", true);
            return; }
        
        if (_viewModel.HasFailedThisExam) {
            UserViewModel.ShowStatusMessage(StatusMessage,"Već ste pali na ovom ispitu i već ste ga ponovo prijavili!", true);
            return; }

        if (_viewModel.IsAlreadyEnrolled) {
            UserViewModel.ShowStatusMessage(StatusMessage,"Već ste prijavili ispit za ovaj jezik i nivo!", true);
            return; }
        
        try {
            await _viewModel.EnrollStudentToExam(_viewModel.SelectedExam.Id);
            UserViewModel.ShowStatusMessage(StatusMessage,"Uspešno ste prijavili ispit!", false);
            await LoadData();
            ClearSelection();
        }
        catch (Exception ex) { UserViewModel.ShowStatusMessage(StatusMessage,ex.Message, true); }
    }
    
    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}