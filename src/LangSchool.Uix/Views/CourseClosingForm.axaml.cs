using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using LangSchool.Application.Domain;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Course;
using LangSchool.Application.Services.ServiceInterfaces;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class CourseClosingForm : Window
{
    private readonly CourseClosingViewModel _viewModel;
    
    public CourseClosingForm(CourseClosingViewModel viewModel) 
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        ClosingDatePicker.SelectedDate = viewModel.SelectedDate;
        if (!viewModel.NextLevelEnabled)
        {
            NextLevelButton.IsEnabled = false;
            NextLevelButton.IsVisible = false;
        }
    }
    private void SameLevelButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.CloseCourseSameLevel();
        PopupWindow.ShowMessage(this, "Uspešno zatvaranje", "Kurs je uspešno zatvoren i novi kurs je uspešno dodat.");
        Close(true);
    }
    private void NextLevelButton_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.CloseCourseNextLevel();
        PopupWindow.ShowMessage(this, "Uspešno zatvaranje", "Kurs je uspešno zatvoren i novi kurs je uspešno dodat.");
        Close(true);
    }
    
}