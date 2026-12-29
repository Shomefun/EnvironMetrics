using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

namespace Electricity_grid_extraction.Models
{
    public class NumberToStringConverter : JsonConverter<string?>
    {
        public override string? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.String)
                return reader.GetString();

            if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetDecimal().ToString(
                    CultureInfo.InvariantCulture);
            }

            throw new JsonException(
                $"Invalid string value: {reader.TokenType}");
        }

        public override void Write(
            Utf8JsonWriter writer,
            string? value,
            JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteNullValue();
            else
                writer.WriteStringValue(value);
        }
    }
}