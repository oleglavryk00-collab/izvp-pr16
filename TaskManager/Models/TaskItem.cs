using System.ComponentModel;

namespace TaskManager.Models;

public class TaskItem : INotifyPropertyChanged
{
    private bool isDone;

    public TaskItem(string title)
    {
        Title = title;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title { get; }

    public bool IsDone
    {
        get => isDone;
        set
        {
            isDone = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsDone)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusText)));
        }
    }

    public string StatusText => isDone ? "Виконано" : "Не виконано";
}
