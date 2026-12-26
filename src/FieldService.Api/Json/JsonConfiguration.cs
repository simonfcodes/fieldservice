using System.Text.Json;
using System.Text.Json.Serialization;
namespace FieldService.Api.Json;

public static class JsonConfiguration
{
    public static void Apply(JsonSerializerOptions options)
    {
        options.Converters.Add(new IsoDurationJsonConverter());
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));
        options.RespectRequiredConstructorParameters = true;
        options.RespectNullableAnnotations = true;
    }
}
