using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;

namespace FieldService.Api.Json;

public sealed class IsoDurationJsonConverter : JsonConverter<TimeSpan>
{
    public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("Duration must be a string.");
        
        var text = reader.GetString() ?? throw new JsonException("Duration must not be null.");
        try
        {
            return XmlConvert.ToTimeSpan(text);
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            throw new JsonException("Invalid duration format.", ex);
        }

    }

    public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(XmlConvert.ToString(value));
    }
}
