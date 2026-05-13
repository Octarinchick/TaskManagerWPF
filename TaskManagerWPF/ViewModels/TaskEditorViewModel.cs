using System;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManagerWPF.Models;
using TaskStatus = TaskManagerWPF.Models.TaskStatus;

namespace TaskManagerWPF.ViewModels;

public partial class TaskEditorViewModel : ObservableValidator
{
    [ObservableProperty]
    [Required(ErrorMessage = "Название задачи обязательно")]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private DateTime _createdDate = DateTime.Now;

    [ObservableProperty]
    private TaskStatus _status = TaskStatus.New;

    [ObservableProperty]
    private Priority _priority = Priority.Medium;

    public static TaskEditorViewModel FromModel(TaskItem item) => new()
    {
        Title = item.Title,
        Description = item.Description,
        CreatedDate = item.CreatedDate,
        Status = item.Status,
        Priority = item.Priority
    };

    public TaskItem ToModel(TaskItem? existing = null)
    {
        var item = existing ?? new TaskItem();
        item.Title = Title;
        item.Description = Description;
        item.CreatedDate = CreatedDate;
        item.Status = Status;
        item.Priority = Priority;
        return item;
    }
}