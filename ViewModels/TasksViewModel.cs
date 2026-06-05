using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nimbus.Models;
using Nimbus.Services;

namespace Nimbus.ViewModels;

/// <summary>Task list page. Demonstrates list editing, checkboxes, a combo box and
/// commands, all driven through the <see cref="ITaskService"/> backend.</summary>
public sealed partial class TasksViewModel : PageViewModelBase
{
    private readonly ITaskService _tasks;

    public TasksViewModel(ITaskService tasks)
    {
        _tasks = tasks;
        Items = new ObservableCollection<TaskItem>(_tasks.GetAll());
        Items.CollectionChanged += (_, _) => OnPropertyChanged(nameof(RemainingText));
        foreach (var item in Items)
        {
            item.PropertyChanged += (_, _) => OnPropertyChanged(nameof(RemainingText));
        }
    }

    public override string Key => "tasks";
    public override string Title => "Tasks";
    public override string Description => "Track your to-dos with priorities.";
    public override string Icon => "✅";
    public override string Accent => "#00B894";

    public ObservableCollection<TaskItem> Items { get; }

    public TaskPriority[] Priorities { get; } =
        [TaskPriority.Low, TaskPriority.Normal, TaskPriority.High];

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private TaskPriority _newPriority = TaskPriority.Normal;

    public string RemainingText
    {
        get
        {
            var remaining = Items.Count(i => !i.IsDone);
            return $"{remaining} of {Items.Count} remaining";
        }
    }

    private bool CanAdd() => !string.IsNullOrWhiteSpace(NewTitle);

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        var item = _tasks.Add(NewTitle.Trim(), NewPriority);
        item.PropertyChanged += (_, _) => OnPropertyChanged(nameof(RemainingText));
        Items.Add(item);
        NewTitle = string.Empty;
        NewPriority = TaskPriority.Normal;
    }

    partial void OnNewTitleChanged(string value) => AddCommand.NotifyCanExecuteChanged();

    [RelayCommand]
    private void Remove(TaskItem item)
    {
        _tasks.Remove(item);
        Items.Remove(item);
    }
}
