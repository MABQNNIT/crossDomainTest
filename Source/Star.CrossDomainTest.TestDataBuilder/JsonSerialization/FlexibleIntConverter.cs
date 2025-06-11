using System.Text.Json;
using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.TestDataBuilder.JsonSerialization;

internal class FlexibleIntConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Hvis det er et tal, returnér direkte
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int numberValue))
        {
            return numberValue;
        }

        // Hvis det er en streng, prøv at parse til int
        if (reader.TokenType == JsonTokenType.String && int.TryParse(reader.GetString(), out int stringValue))
        {
            return stringValue;
        }

        throw new JsonException("Invalid value for int.");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        // Skriv som tal
        writer.WriteNumberValue(value);
    }
}




