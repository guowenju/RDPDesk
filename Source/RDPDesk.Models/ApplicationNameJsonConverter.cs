using System;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace RDPDesk.Models;

/// <summary>Unknown retired tool names are ignored when loading existing workspace settings.</summary>
public sealed class ApplicationNameJsonConverter : JsonConverter<ApplicationName>
{
    public override ApplicationName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String when string.Equals(reader.GetString(), nameof(ApplicationName.RemoteDesktop), StringComparison.OrdinalIgnoreCase) => ApplicationName.RemoteDesktop,
            JsonTokenType.Number when reader.TryGetInt32(out var value) && value == (int)ApplicationName.RemoteDesktop => ApplicationName.RemoteDesktop,
            JsonTokenType.String or JsonTokenType.Number => ApplicationName.None,
            _ => throw new JsonException("Expected an application name or numeric identifier.")
        };
    }
    public override void Write(Utf8JsonWriter writer, ApplicationName value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value == ApplicationName.RemoteDesktop ? nameof(ApplicationName.RemoteDesktop) : nameof(ApplicationName.None));
}
