using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RestWithASPNET10.JsonSerializers
{
    public class DateSerializer : JsonConverter<DateTime?>
    {
        private const string Format = "dd/MM/yyyy";

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String &&
                DateTime.TryParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            throw new JsonException($"Data inválida. Use o formato {Format}.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value?.ToString(Format, CultureInfo.InvariantCulture));
        }
    }
}
