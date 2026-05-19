using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Uix.ViewModels; 

namespace LangSchool.Uix.Views;

public partial class ExamEnrollmentWindow : Window
{
    private readonly long _studentId;
    private readonly ExamEnrollmentService _examEnrollmentService;
    private ObservableCollection<ExamSessionViewModel> _exams;
    private ExamSessionViewModel? _selectedExam; 
    
    public ExamEnrollmentWindow(long studentId)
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
    }
    
    private void LoadData()
    {
        try
        {
            var exams = _examEnrollmentService.GetAvailableExamsForStudent(_studentId);
            _exams.Clear();
            
            foreach (var exam in exams)
            {
                bool hasPassed = _examEnrollmentService.HasStudentPassedExam(_studentId, exam.Language, exam.LanguageLevel);
                if (hasPassed) continue;
                
                var enrolledCount = _examEnrollmentService.GetEnrolledCountForExam(exam.Id);
                var isEnrolled = _examEnrollmentService.IsStudentEnrolledInExam(_studentId, exam.Id);
                
                if (!isEnrolled && (exam.MaxStudents - enrolledCount) > 0)
                {
                    exam.CurrentEnrolled = enrolledCount; 
                    var viewModel = new ExamSessionViewModel(exam);
                    viewModel.AvailableSpots = exam.MaxStudents - enrolledCount;
                    _exams.Add(viewModel);
                }
            }
        
            if (_exams.Count == 0)
            {
                ShowStatusMessage("Trenutno nema dostupnih ispita.", false);
            }
        }
        catch (Exception ex)
        {
            ShowStatusMessage(ex.Message, true);
        }
    }
    
    private void EnrollButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedExam == null)
        {
            ShowStatusMessage("Izaberite ispit iz tabele!", true);
            return;
        }

        bool passedExam = _examEnrollmentService.HasStudentPassedExam(_studentId,
            _selectedExam.Language, Enum.Parse<LanguageLevel>(_selectedExam.LanguageLevel));
        if (passedExam)
        {
            ShowStatusMessage("Već ste položili ispit za ovaj jezik i nivo. Ne možete ga opet polagati!", true);
            return;
        }
        
        bool hasFailedThisExam = _examEnrollmentService.HasStudentFailedThisExam(_studentId, _selectedExam.Id);
        if (hasFailedThisExam)
        {
            ShowStatusMessage("Već ste pali na ovom ispitu i već ste ga ponovo prijavili!", true);
            return;
        }

        bool alreadyEnrolled = _examEnrollmentService.HasStudentPassedLanguageLevel(_studentId,
            _selectedExam.Language, Enum.Parse<LanguageLevel>(_selectedExam.LanguageLevel));
        if (alreadyEnrolled)
        {
            ShowStatusMessage("Već ste prijavili ispit za ovaj jezik i nivo!", true);
            return;
        }
        
        try
        {
            _examEnrollmentService.EnrollStudentToExam(_studentId, _selectedExam.Id);
            ShowStatusMessage("Uspešno ste prijavili ispit!", false);
            LoadData();
            _selectedExam = null;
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