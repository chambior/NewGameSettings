using System.Globalization;
using System.Reflection;
using System.Xml.Serialization;
using Microsoft.Xna.Framework.Input;
using StardewValley;

namespace NewGameSettings;

/// <summary>Copies settings into the game options, using the same names as in save files.</summary>
public static class OptionsApplier
{
    /// <returns>The number of settings applied. Invalid entries are reported and skipped.</returns>
    public static int Apply(Options options, IDictionary<string, object?> settings, Action<string> warn)
    {
        Dictionary<string, MemberInfo> members = GetMembers();
        int count = 0;

        foreach ((string name, object? value) in settings)
        {
            if (!members.TryGetValue(name, out MemberInfo? member))
            {
                warn($"Unknown setting, skipped: {name}");
                continue;
            }

            try
            {
                if (member is FieldInfo field)
                    field.SetValue(options, Parse(value, field.FieldType));
                else
                    ((PropertyInfo)member).SetValue(options, Parse(value, ((PropertyInfo)member).PropertyType));
                count++;
            }
            catch (Exception ex)
            {
                warn($"Invalid value for {name}, skipped: {value} ({ex.Message})");
            }
        }

        return count;
    }

    private static Dictionary<string, MemberInfo> GetMembers()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public;
        IEnumerable<MemberInfo> fields = typeof(Options).GetFields(flags);
        IEnumerable<MemberInfo> properties = typeof(Options).GetProperties(flags).Where(p => p.GetSetMethod() != null);

        return fields.Concat(properties)
            .Where(m => m.GetCustomAttribute<XmlIgnoreAttribute>() == null)
            .ToDictionary(m => m.GetCustomAttribute<XmlElementAttribute>()?.ElementName is { Length: > 0 } xmlName ? xmlName : m.Name);
    }

    private static object Parse(object? value, Type type)
    {
        string text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        if (type == typeof(InputButton[]))
            return text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(ParseButton).ToArray() is { Length: > 0 } buttons
                ? buttons
                : throw new FormatException("no keys");
        if (type.IsEnum)
            return ParseEnum(type, text);
        return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
    }

    private static InputButton ParseButton(string text)
    {
        if (text.Equals("MouseLeft", StringComparison.OrdinalIgnoreCase))
            return new InputButton(mouseLeft: true);
        if (text.Equals("MouseRight", StringComparison.OrdinalIgnoreCase))
            return new InputButton(mouseLeft: false);
        return new InputButton((Keys)ParseEnum(typeof(Keys), text));
    }

    private static object ParseEnum(Type type, string text)
    {
        object parsed = Enum.Parse(type, text, ignoreCase: true);
        return Enum.IsDefined(type, parsed) ? parsed : throw new FormatException("unknown name");
    }
}
