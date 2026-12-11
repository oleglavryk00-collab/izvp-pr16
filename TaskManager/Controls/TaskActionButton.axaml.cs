using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace TaskManager.Controls;

public partial class TaskActionButton : UserControl
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<TaskActionButton, string>(nameof(Text), "");

    public static readonly StyledProperty<IBrush> ButtonColorProperty =
        AvaloniaProperty.Register<TaskActionButton, IBrush>(nameof(ButtonColor), Brushes.Gray);

    public TaskActionButton()
    {
        InitializeComponent();
    }

    public event EventHandler? Clicked;

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public IBrush ButtonColor
    {
        get => GetValue(ButtonColorProperty);
        set => SetValue(ButtonColorProperty, value);
    }

    private void Button_Click(object? sender, RoutedEventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}
