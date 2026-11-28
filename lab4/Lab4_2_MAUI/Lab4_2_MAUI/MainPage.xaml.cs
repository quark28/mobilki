using System.ComponentModel;

namespace Lab4_2_MAUI;

public partial class MainPage : ContentPage
{
    DateTime trigger;

    public MainPage()
    {
        InitializeComponent();

        var t = Application.Current!.Dispatcher.CreateTimer();
        t.Interval = TimeSpan.FromSeconds(1);

        t.Tick += (s, e) =>
        {
            if (Sw.IsToggled && DateTime.Now >= trigger)
            {
                Sw.IsToggled = false;

                MainThread.BeginInvokeOnMainThread(
                    async () => await DisplayAlert(
                        "Напоминание",
                        $"Мероприятие «{Ent.Text}» началось",
                        "OK"));
            }
        };

        t.Start();
    }

    void OnTimePickerChanged(object s, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TimePicker.Time))
        {
            SetTrigger();
        }
    }

    void OnSwitchToggled(object s, ToggledEventArgs e)
    {
        SetTrigger();
    }

    void SetTrigger()
    {
        if (Sw.IsToggled)
        {
            trigger = DateTime.Today + TmPicker.Time;

            if (trigger < DateTime.Now)
            {
                trigger += TimeSpan.FromDays(1);
            }
        }
    }
}