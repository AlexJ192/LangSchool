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
    private ObservableCollection<ExamSessionViewModel> _completedExams;
    private ExamSessionViewModel? _selectedExam;
    
    public MyExamsEnrollmentWindow(long studentId)
    {
        InitializeComponent();
        _studentId = studentId;
        _examEnrollmentService = new ExamEnrollmentService();
        _exams = new ObservableCollection<ExamSessionViewModel>(); 
        _completedExams = new ObservableCollection<ExamSessionViewModel>();
        ExamsGrid.ItemsSource = _exams;
        CompletedExamsList.ItemsSource = _completedExams;
        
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
            var allEnrollments = _examEnrollmentService.GetExamEnrollmentsForStudent(_studentId);
            
            _completedExams.Clear();
            _exams.Clear();
            
            foreach (var enrollment in allEnrollments)
            {
                var exam = _examEnrollmentService.GetExamById(enrollment.ExamId);
                if (exam == null) continue;
                
                var viewModel = new ExamSessionViewModel(exam);
                
                if (enrollment.Status == ExamEnrollmentStatus.Accepted)
                {
                    _exams.Add(viewModel);
                }
                else if (enrollment.Status == ExamEnrollmentStatus.Passed)
                {
                    viewModel.Grade = _examEnrollmentService.GetGradeForExam(_studentId, exam.Id);
                    viewModel.ExamStatus = "Položio";
                    _completedExams.Add(viewModel);
                }
                else if (enrollment.Status == ExamEnrollmentStatus.Failed)
                {
                    viewModel.Grade = _examEnrollmentService.GetGradeForExam(_studentId, exam.Id);
                    viewModel.ExamStatus = "Pao";
                    _completedExams.Add(viewModel);
                }
            }
            NoPassedMessage.IsVisible = _completedExams.Count == 0;
            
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