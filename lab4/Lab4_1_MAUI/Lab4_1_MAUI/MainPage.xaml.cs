namespace Lab4_1_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Recalculate();
    }

    void OnDateSelected(object s, DateChangedEventArgs e)
    {
        Recalculate();
    }

    void OnSwitchToggled(object s, ToggledEventArgs e)
    {
        Recalculate();
    }

    void Recalculate()
    {
        var d = endDatePicker.Date - startDatePicker.Date
            + (includeSwitch.IsToggled
                ? TimeSpan.FromDays(1)
                : TimeSpan.Zero);

        resultLabel.Text = d.Days.ToString();
    }
}