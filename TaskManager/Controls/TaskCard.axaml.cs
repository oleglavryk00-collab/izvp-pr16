using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace TaskManager.Controls;

public partial class TaskCard : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<TaskCard, string>(nameof(Title), "");

    public static readonly StyledProperty<bool> IsDoneProperty =
        AvaloniaProperty.Register<TaskCard, bool>(nameof(IsDone));

    public TaskCard()
    {
        InitializeComponent();
    }

    public event EventHandler? DoneClicked;

    public event EventHandler? DeleteClicked;

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsDone
    {
        get => GetValue(IsDoneProperty);
        set => SetValue(IsDoneProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsDoneProperty)
        {
            StatusText.Text = IsDone ? "Виконано" : "Не виконано";
            StatusText.Foreground = IsDone ? Brushes.SeaGreen : Brushes.Gray;
        }
    }

    private void DoneButton_Clicked(object? sender, EventArgs e)
    {
        DoneClicked?.Invoke(this, EventArgs.Empty);
    }

    private void DeleteButton_Clicked(object? sender, EventArgs e)
    {
        DeleteClicked?.Invoke(this, EventArgs.Empty);
    }
}
