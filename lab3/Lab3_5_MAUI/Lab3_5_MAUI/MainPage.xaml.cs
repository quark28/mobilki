using System.Diagnostics;

namespace Lab3_5_MAUI;

public partial class MainPage : ContentPage
{
    private readonly Stopwatch stopwatch = new();
    private IDispatcherTimer? rotationTimer;
    private bool animationInProgress;

    public MainPage() => InitializeComponent();

    private void OnButtonPressed(object sender, EventArgs args)
    {
        if (animationInProgress) return;
        animationInProgress = true;
        stopwatch.Restart();
        rotationTimer ??= Dispatcher.CreateTimer();
        rotationTimer.Interval = TimeSpan.FromMilliseconds(20);
        rotationTimer.Tick -= OnRotationTick;
        rotationTimer.Tick += OnRotationTick;
        rotationTimer.Start();
    }

    private void OnRotationTick(object? sender, EventArgs args)
    {
        label.Rotation = 360 * (stopwatch.Elapsed.TotalSeconds % 1);
    }

    private void OnButtonReleased(object sender, EventArgs args)
    {
        animationInProgress = false;
        stopwatch.Stop();
        rotationTimer?.Stop();
    }

    private void OnSwitchToggled(object sender, ToggledEventArgs args)
    {
        button.FontAttributes = args.Value ? FontAttributes.Bold : FontAttributes.None;
    }
}
