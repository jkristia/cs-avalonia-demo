using CommunityToolkit.Mvvm.ComponentModel;

namespace Nimbus.Models;

/// <summary>
/// A single to-do item. Lives in the backend/domain layer; the UI binds to it
/// but never constructs the domain rules around it.
/// </summary>
public partial class TaskItem : ObservableObject
{
    [ObservableProperty]
    private string _title;

    [ObservableProperty]
    private bool _isDone;

    [ObservableProperty]
    private TaskPriority _priority;

    public TaskItem(string title, TaskPriority priority = TaskPriority.Normal, bool isDone = false)
    {
        _title = title;
        _priority = priority;
        _isDone = isDone;
    }
}

public enum TaskPriority
{
    Low,
    Normal,
    High
}
