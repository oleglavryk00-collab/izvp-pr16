using System.Collections.ObjectModel;
using System.Linq;

namespace TaskManager.Models;

public class TaskList
{
    public ObservableCollection<TaskItem> Items { get; } = new();

    public bool Add(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return false;
        }

        Items.Add(new TaskItem(title.Trim()));
        return true;
    }

    public void ToggleDone(TaskItem task)
    {
        task.IsDone = !task.IsDone;
    }

    public void Remove(TaskItem task)
    {
        Items.Remove(task);
    }

    public int CountNotDone()
    {
        return Items.Count(t => !t.IsDone);
    }
}
