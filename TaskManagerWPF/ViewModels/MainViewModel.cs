using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using TaskStatus = TaskManagerWPF.Models.TaskStatus; 
using Priority = TaskManagerWPF.Models.Priority;       
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagerWPF.Models;
using TaskManagerWPF.Services;

namespace TaskManagerWPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDataService _dataService;
    private readonly List<TaskItem> _allTasks = new();

    public ObservableCollection<TaskItem> DisplayTasks { get; } = new();
    
    public ObservableCollection<TaskStatus> Statuses { get; } = new(
        Enum.GetValues<TaskStatus>().Cast<TaskStatus>());
    
    public ObservableCollection<Priority> Priorities { get; } = new(
        Enum.GetValues<Priority>().Cast<Priority>());
    
    public ObservableCollection<string> SortOptions { get; } = new() 
    { "Дата создания", "Название" };

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private TaskStatus? _filterStatus;
    [ObservableProperty] private Priority? _filterPriority;
    [ObservableProperty] private string _selectedSortOption = "Дата создания";
    [ObservableProperty] private TaskEditorViewModel? _editor;
    [ObservableProperty] private TaskItem? _selectedTask;
    [ObservableProperty] private bool _isEditorOpen;

    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;
        LoadData();
    }
    
    partial void OnSearchTextChanged(string value) => RefreshView();
    partial void OnFilterStatusChanged(TaskStatus? value) => RefreshView();
    partial void OnFilterPriorityChanged(Priority? value) => RefreshView();
    partial void OnSelectedSortOptionChanged(string value) => RefreshView();

    [RelayCommand]
    private void OpenEditor(TaskItem? item)
    {
        Editor = item == null 
            ? new TaskEditorViewModel() 
            : TaskEditorViewModel.FromModel(item);
        
        SelectedTask = item;
        IsEditorOpen = true;
        
    }

    [RelayCommand]
    private void CloseEditor()
    {
        IsEditorOpen = false;
        Editor = null;
        SelectedTask = null;
    }

    [RelayCommand]
    private void SaveTask()
    {
        if (Editor == null) return;
        
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(Editor);
        bool isValid = Validator.TryValidateObject(Editor, context, validationResults, true);

        if (!isValid)
        {
            var firstError = validationResults.FirstOrDefault()?.ErrorMessage;
            MessageBox.Show(
                firstError ?? "Проверьте правильность заполнения полей", 
                "Ошибка валидации", 
                MessageBoxButton.OK, 
                MessageBoxImage.Warning);
            return;
        }
        
        var model = Editor.ToModel(SelectedTask);
        
        if (SelectedTask == null)
        {
            _allTasks.Add(model);
            DisplayTasks.Add(model);
        }
        else
        {
            var idx = _allTasks.IndexOf(SelectedTask);
            if (idx >= 0)
            {
                _allTasks[idx] = model;
                var dispIdx = DisplayTasks.IndexOf(SelectedTask);
                if (dispIdx >= 0)
                    DisplayTasks[dispIdx] = model;
            }
        }
        
        _dataService.Save(_allTasks);
        CloseEditorCommand.Execute(null);
    }

    [RelayCommand]
    private void DeleteTask(TaskItem? item)
    {
        if (item == null) return;
        
        var result = MessageBox.Show(
            $"Удалить задачу \"{item.Title}\"?", 
            "Подтверждение", 
            MessageBoxButton.YesNo, 
            MessageBoxImage.Question);
        
        if (result != MessageBoxResult.Yes) return;

        if (_allTasks.Remove(item))
        {
            DisplayTasks.Remove(item);
            _dataService.Save(_allTasks);
        }
    }

    private void LoadData()
    {
        try
        {
            _allTasks.Clear();
            _allTasks.AddRange(_dataService.Load());
            RefreshView();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось загрузить данные:\n{ex.Message}", 
                "Ошибка", 
                MessageBoxButton.OK, 
                MessageBoxImage.Error);
        }
    }

    private void RefreshView()
    {
        IEnumerable<TaskItem> query = _allTasks.AsEnumerable();
        
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = query.Where(t => 
                t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }
        
        if (FilterStatus.HasValue) 
            query = query.Where(t => t.Status == FilterStatus.Value);
        if (FilterPriority.HasValue) 
            query = query.Where(t => t.Priority == FilterPriority.Value);
        
        query = SelectedSortOption switch
        {
            "Название" => query.OrderBy(t => t.Title),
            _ => query.OrderByDescending(t => t.CreatedDate)
        };
        
        DisplayTasks.Clear();
        foreach (var task in query) 
            DisplayTasks.Add(task);
    }
}