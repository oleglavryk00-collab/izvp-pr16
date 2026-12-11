using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TaskManager.Controls;
using TaskManager.Models;

namespace TaskManager;

public partial class MainWindow : Window
{
    private readonly TaskList tasks = new();

    public MainWindow()
    {
        InitializeComponent();
        TasksItemsControl.ItemsSource = tasks.Items;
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

    private void TaskCard_DoneClicked(object? sender, EventArgs e)
    {
        if (sender is TaskCard card && card.DataContext is TaskItem task)
        {
            tasks.ToggleDone(task);
            UpdateCounter();
        }
    }

    private void TaskCard_DeleteClicked(object? sender, EventArgs e)
    {
        if (sender is TaskCard card && card.DataContext is TaskItem task)
        {
            tasks.Remove(task);
            UpdateCounter();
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
