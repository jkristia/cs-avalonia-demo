using System.Collections.Generic;
using Nimbus.Models;

namespace Nimbus.Services;

/// <summary>In-memory implementation of <see cref="ITaskService"/>, seeded with
/// sample data. A real app would back this with a database or web API.</summary>
public sealed class TaskService : ITaskService
{
    private readonly List<TaskItem> _items = new()
    {
        new TaskItem("Review pull requests", TaskPriority.High),
        new TaskItem("Update the design system tokens", TaskPriority.Normal),
        new TaskItem("Reply to the support inbox", TaskPriority.Normal, isDone: true),
        new TaskItem("Plan next sprint", TaskPriority.High),
        new TaskItem("Water the office plants", TaskPriority.Low, isDone: true),
    };

    public IReadOnlyList<TaskItem> GetAll() => _items;

    public TaskItem Add(string title, TaskPriority priority)
    {
        var item = new TaskItem(title, priority);
        _items.Add(item);
        return item;
    }

    public void Remove(TaskItem item) => _items.Remove(item);
}
