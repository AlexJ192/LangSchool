using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels; 

namespace LangSchool.Uix.Views;

public partial class MyExamsEnrollmentWindow : Window
{
    private readonly long _studentId;
    private readonly ExamEnrollmentService _examEnrollmentService;
    private ObservableCollection<ExamSessionViewModel> _exams;
    private ExamSessionViewModel? _selectedExam;
    
    public MyExamsEnrollmentWindow(long studentId)
    {
        InitializeComponent();
        _studentId = studentId;
        _examEnrollmentService = new ExamEnrollmentService();
        _exams = new ObservableCollection<ExamSessionViewModel>(); 
        ExamsGrid.ItemsSource = _exams;
        
        ExamsGrid.SelectionChanged += ExamsGrid_SelectionChanged;
        
        LoadData();
    }
    
    private void ExamsGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedExam = ExamsGrid.SelectedItem as ExamSessionViewModel;
        CancelButton.IsEnabled = _selectedExam != null;
    }
    
    private void LoadData()
    {
        try
        {
            var exams = _examEnrollmentService.GetStudentUpcomingExams(_studentId);
            _exams.Clear();
            
            foreach (var exam in exams)
            {
                var viewModel = new ExamSessionViewModel(exam); 
                _exams.Add(viewModel);
            }
            if (_exams.Count == 0)
            {
                ShowStatusMessage("Trenutno nemate prijavljenih ispita.", false);
                CancelButton.IsEnabled = false;
            }
        }
        catch (Exception ex)
        {
            ShowStatusMessage(ex.Message, true);
        }
    }
    
    private void CancelEnrollmentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedExam == null)
        {
            ShowStatusMessage("Izaberite ispit koji želite da otkažete!", true);
            return;
        }

        try 
        { 
            _examEnrollmentService.CancelExamEnrollment(_studentId, _selectedExam.Id); 
            ShowStatusMessage("Uspešno ste otkazali prijavu na ispit.", false); 
            LoadData();
            _selectedExam = null;
            CancelButton.IsEnabled = false;
        }
        catch (Exception ex) 
        { 
            ShowStatusMessage(ex.Message, true);
        }
    }
    
    private void ShowStatusMessage(string message, bool isError)
    {
        StatusMessage.Text = message;
        StatusMessage.Foreground = isError ? Avalonia.Media.Brushes.Red : Avalonia.Media.Brushes.Green;
        StatusMessage.IsVisible = true;
    }
    
    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}