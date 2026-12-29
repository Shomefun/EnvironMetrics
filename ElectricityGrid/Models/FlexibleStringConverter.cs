using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Electricity_grid_extraction.Models
{
    public class FlexibleStringConverter : JsonConverter<string>
    {
        public override string? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetString();
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                using var value = JsonDocument.ParseValue(ref reader);
                return value.RootElement.GetRawText();
            }

            throw new JsonException(
                $"Expected a string or number, but got {reader.TokenType}.");
        }

        public override void Write(
            Utf8JsonWriter writer,
            string value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}