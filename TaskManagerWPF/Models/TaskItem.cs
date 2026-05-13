using System;

namespace TaskManagerWPF.Models;

public class TaskItem : IEquatable<TaskItem>
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public TaskStatus Status { get; set; } = TaskStatus.New;
    public Priority Priority { get; set; } = Priority.Medium;

    public bool Equals(TaskItem? other) => other is not null && Id == other.Id;
    public override bool Equals(object? obj) => Equals(obj as TaskItem);
    public override int GetHashCode() => Id.GetHashCode();
}