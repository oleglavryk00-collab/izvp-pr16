using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TaskManager.Models;

namespace TaskManager;

public partial class MainWindow : Window
{
    private readonly TaskList tasks = new();

    public MainWindow()
    {
        InitializeComponent();
        TasksListBox.ItemsSource = tasks.Items;
        UpdateCounter();
    }

    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        AddTask();
    }

    private void TaskTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddTask();
        }
    }

    private void DoneButton_Click(object? sender, RoutedEventArgs e)
    {
        if (TasksListBox.SelectedItem is TaskItem task)
        {
            tasks.ToggleDone(task);
            MessageText.Text = "";
            UpdateCounter();
        }
        else
        {
            MessageText.Text = "Спочатку виберіть завдання у списку.";
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (TasksListBox.SelectedItem is TaskItem task)
        {
            tasks.Remove(task);
            MessageText.Text = "";
            UpdateCounter();
        }
        else
        {
            MessageText.Text = "Спочатку виберіть завдання у списку.";
        }
    }

    private void AddTask()
    {
        if (tasks.Add(TaskTextBox.Text))
        {
            TaskTextBox.Text = "";
            MessageText.Text = "";
            UpdateCounter();
        }
        else
        {
            MessageText.Text = "Введіть текст завдання.";
        }

        TaskTextBox.Focus();
    }

    private void UpdateCounter()
    {
        CounterText.Text = "Невиконаних завдань: " + tasks.CountNotDone();
    }
}
