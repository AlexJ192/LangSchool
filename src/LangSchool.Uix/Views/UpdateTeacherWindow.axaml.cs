using Avalonia.Controls;
using Avalonia.Interactivity;
using LangSchool.Application.Database.Repositories;
using LangSchool.Application.Domain;
using LangSchool.Application.FileSystem.CsvRepositories;
using LangSchool.Application.Services;
using LangSchool.Application.Services.DTOs.Teacher;
using LangSchool.FileSystem.Repositories;
using LangSchool.Uix.ViewModels;

namespace LangSchool.Uix.Views;

public partial class UpdateTeacherWindow : Window
{
    private readonly TeacherViewModel _viewModel;
    private TeacherService _teacherService;
    private Teacher? _selectedTeacher;

    public UpdateTeacherWindow()
    {
        InitializeComponent();
        _teacherService = new TeacherService(new TeacherDbRepository(), new TeacherCsvRepository(), new CourseCsvRepository(), new UndoRedoActionCsvRepository());
        _viewModel=new TeacherViewModel(_teacherService);
        DataContext = _viewModel;
        _viewModel.PaginationChanged += UpdatePageDisplay;
        TeachersGrid.ItemsSource = _viewModel.Teachers;
        UpdatePageDisplay();
        _viewModel.LoadAllTeachers();
        TeachersGrid.SelectionChanged += TeachersGrid_SelectionChanged;
    }
    private void SortByName_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByName();
    private void SortBySurname_Click(object? sender, RoutedEventArgs e) => _viewModel.SortBySurname();
    private void SortByGender_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByGender();
    private void SortByDateOfBirth_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByDate();
    private void SortByPhoneNumber_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByPhoneNumber();
    private void SortByEmail_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByEmailAddress();
    private void SortByLanguage_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByLanguageTeacher();
    private void SortByLevel_Click(object? sender, RoutedEventArgs e) => _viewModel.SortByLanguageLevelTeacher();
    private void UpdatePageDisplay() => PageInfoTextBlock.Text = _viewModel.UpdatePageDisplay();
    private void FirstPage_Click(object? sender, RoutedEventArgs e) => _viewModel.FirstPage();
    private void LastPage_Click(object? sender, RoutedEventArgs e) => _viewModel.LastPage();
    private void PreviousPage_Click(object? sender, RoutedEventArgs e) => _viewModel.PreviousPage();
    private void NextPage_Click(object? sender, RoutedEventArgs e) => _viewModel.NextPage();

    private void TeachersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedTeacher = TeachersGrid.SelectedItem as Teacher;

        if (_selectedTeacher != null)
        {
            UserViewModel.PopulateForm(_selectedTeacher, NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox, PasswordBox, LanguageBox, LanguageLevelBox);
            UpdateButton.IsEnabled = true;
        }
        else
        {
            UpdateButton.IsEnabled = false;
        }
    }

    private void UpdateTeacherButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedTeacher == null)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, "Niste izabrali predavača!", isError: true);
            return;
        }

        try
        {
            string email = string.IsNullOrWhiteSpace(EmailBox.Text) ? _selectedTeacher.EmailAddress : EmailBox.Text;
            TeacherInputDto inputDto = new TeacherInputDto
            {
                Id = _selectedTeacher.Id,
                Name = NameBox.Text ?? "",
                Surname = SurnameBox.Text ?? "",
                Gender = UserViewModel.GetGenderFromDisplay(GenderBox),
                DateOfBirth = DatePicker.SelectedDate?.DateTime ?? DateTime.Now,
                PhoneNumber = PhoneBox.Text ?? "",
                EmailAddress = email,
                Password = PasswordBox.Text ?? "",
                Language = LanguageBox.Text ?? "",
                LanguageLevel = LanguageLevelBox.Text ?? "",
                DateAdded = _selectedTeacher.DateAdded
            };
            _teacherService.UpdateTeacher(inputDto);

            UserViewModel.ShowStatusMessage(StatusMessage, "Predavač je uspesno izmenjen!", isError: false);
            _viewModel.LoadAllTeachers();

            UserViewModel.CleanForm(NameBox, SurnameBox, GenderBox, DatePicker, PhoneBox, EmailBox,
                PasswordBox, LanguageBox, LanguageLevelBox);

            UpdateButton.IsEnabled = false;
            _selectedTeacher = null;
        }
        catch (Exception ex)
        {
            UserViewModel.ShowStatusMessage(StatusMessage, ex.Message, isError: true);
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
