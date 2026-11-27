using System.Reflection;
using System.Text;

namespace Lab3_5_MAUI;

public class NamedColor
{
    public string Name { get; private set; } = string.Empty;
    public string FriendlyName { get; private set; } = string.Empty;
    public Color Color { get; private set; } = Colors.Transparent;
    public float Red => Color.Red;
    public float Green => Color.Green;
    public float Blue => Color.Blue;
    public static IEnumerable<NamedColor> All { get; }

    static NamedColor()
    {
        var all = new List<NamedColor>();
        var builder = new StringBuilder();
        foreach (var field in typeof(Colors).GetRuntimeFields())
        {
            if (!field.IsPublic || !field.IsStatic || field.FieldType != typeof(Color)) continue;
            var name = field.Name;
            builder.Clear();
            for (var i = 0; i < name.Length; i++)
            {
                if (i != 0 && char.IsUpper(name[i])) builder.Append(' ');
                builder.Append(name[i]);
            }
            all.Add(new NamedColor
            {
                Name = name,
                FriendlyName = builder.ToString(),
                Color = (Color)field.GetValue(null)!
            });
        }
        all.TrimExcess();
        All = all;
    }
}
