namespace Lab4_3_MAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? s)
    {
        var tabs = new TabbedPage();

        tabs.Children.Add(new LocalImages
        {
            Title = "Локальное"
        });

        tabs.Children.Add(new GIFImages
        {
            Title = "GIF"
        });

        return new Window(tabs);
    }
}