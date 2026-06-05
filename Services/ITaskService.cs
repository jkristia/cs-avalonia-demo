using System.Collections.Generic;
using Nimbus.Models;

namespace Nimbus.Services;

/// <summary>Backend contract for managing to-do items. The UI depends on this
/// abstraction, not on a concrete store, so the data source can be swapped freely.</summary>
public interface ITaskService
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem Add(string title, TaskPriority priority);
    void Remove(TaskItem item);
}
