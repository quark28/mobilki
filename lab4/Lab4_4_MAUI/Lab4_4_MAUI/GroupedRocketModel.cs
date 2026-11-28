using System.Collections.ObjectModel;

namespace Lab4_4_MAUI;

public class GroupedRocketModel : ObservableCollection<RocketModel>
{
    public string GroupName { get; set; } = "";

    public string PayLoad { get; set; } = "";
}