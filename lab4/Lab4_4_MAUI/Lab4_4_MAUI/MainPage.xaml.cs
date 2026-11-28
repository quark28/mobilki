using System.Collections.ObjectModel;

namespace Lab4_4_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        var g = new ObservableCollection<GroupedRocketModel>();

        var heavy = new GroupedRocketModel
        {
            GroupName = "Тяжёлые ракеты",
            PayLoad = "более 20 тонн"
        };

        heavy.Add(new()
        {
            Name = "Протон",
            Country = "Россия"
        });

        heavy.Add(new()
        {
            Name = "New Glenn",
            Country = "США"
        });

        var medium = new GroupedRocketModel
        {
            GroupName = "Средние ракеты",
            PayLoad = "5–20 тонн"
        };

        medium.Add(new()
        {
            Name = "Союз-2",
            Country = "Россия"
        });

        medium.Add(new()
        {
            Name = "Falcon 9",
            Country = "США"
        });

        var light = new GroupedRocketModel
        {
            GroupName = "Лёгкие ракеты",
            PayLoad = "до 5 тонн"
        };

        light.Add(new()
        {
            Name = "Electron",
            Country = "Новая Зеландия"
        });

        g.Add(heavy);
        g.Add(medium);
        g.Add(light);

        lstView.ItemsSource = g;
    }

    void OnSelection(object s, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is RocketModel r)
        {
            DisplayAlert(
                "Выбор",
                $"{r.Name}: {r.Country}",
                "OK");
        }
    }
}