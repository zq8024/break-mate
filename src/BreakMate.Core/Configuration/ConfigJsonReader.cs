using System.Text.Json;

namespace BreakMate.Core.Configuration;

/// <summary>
/// Reads a well-formed config JSON document with per-field type tolerance: each field that is
/// missing or has the wrong JSON type independently falls back to its default, so a single bad
/// field never discards the others. A malformed (syntactically invalid) document throws
/// <see cref="JsonException"/>, which the caller treats as the "corrupt file" case.
/// </summary>
public static class ConfigJsonReader
{
    public static BreakMateConfig Read(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            // A valid JSON scalar/array at the root is not a config object — use defaults.
            return ConfigDefaults.Create();
        }

        return new BreakMateConfig
        {
            ReminderMinutes = ReadIntArray(root, "reminderMinutes", ConfigDefaults.ReminderMinutes),
            BreakDurationMinutes = ReadInt(root, "breakDurationMinutes", ConfigDefaults.BreakDurationMinutes),
            SkipRequiresDoubleConfirm = ReadBool(root, "skipRequiresDoubleConfirm", ConfigDefaults.SkipRequiresDoubleConfirm),
            Language = ReadString(root, "language", ConfigDefaults.Language),
            StartWithWindows = ReadBool(root, "startWithWindows", ConfigDefaults.StartWithWindows),
        };
    }

    private static IReadOnlyList<int> ReadIntArray(JsonElement root, string name, IReadOnlyList<int> fallback)
    {
        if (!root.TryGetProperty(name, out var element) || element.ValueKind != JsonValueKind.Array)
        {
            return fallback.ToArray();
        }

        var values = new List<int>();
        foreach (var item in element.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out var value))
            {
                values.Add(value);
            }
        }

        return values;
    }

    private static int ReadInt(JsonElement root, string name, int fallback) =>
        root.TryGetProperty(name, out var element)
        && element.ValueKind == JsonValueKind.Number
        && element.TryGetInt32(out var value)
            ? value
            : fallback;

    private static bool ReadBool(JsonElement root, string name, bool fallback) =>
        root.TryGetProperty(name, out var element)
            ? element.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => fallback,
            }
            : fallback;

    private static string ReadString(JsonElement root, string name, string fallback) =>
        root.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String
            ? element.GetString() ?? fallback
            : fallback;
}
