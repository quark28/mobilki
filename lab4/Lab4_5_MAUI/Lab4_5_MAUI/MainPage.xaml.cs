namespace Lab4_5_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    void OnViewCellTapped(object s, EventArgs e)
    {
        targ.IsVisible = !targ.IsVisible;
        vc.ForceUpdateSize();
    }
}