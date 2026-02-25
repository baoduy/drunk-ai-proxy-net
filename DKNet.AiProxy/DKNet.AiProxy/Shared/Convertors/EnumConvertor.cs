using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DKNet.AiProxy.Shared.Convertors;

/// <summary>
///     Generic enum converter (factory) that:
///     * Serializes any enum (or nullable enum) value to SNAKE_CASE_UPPER (e.g. QrQris -> QR_QRIS)
///     * Deserializes leniently accepting any casing and underscores (e.g. qr_qris, QR_QRIS, qRqRiS)
///     * Falls back to numeric parsing if a number token is provided
/// </summary>
public sealed class EnumConvertorFactory : JsonConverterFactory
{
    #region Methods

    public override bool CanConvert(Type typeToConvert)
    {
        var t = Nullable.GetUnderlyingType(typeToConvert) ?? typeToConvert;
        return t.IsEnum;
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var underlying = Nullable.GetUnderlyingType(typeToConvert);
        if (underlying is not null)
        {
            var converterType = typeof(NullableEnumConverter<>).MakeGenericType(underlying);
            return (JsonConverter)Activator.CreateInstance(converterType)!;
        }

        var enumConverterType = typeof(EnumConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(enumConverterType)!;
    }

    #endregion

    private sealed class EnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
    {
        #region Methods

        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                var number = reader.GetInt32();
                if (Enum.IsDefined(typeof(TEnum), number))
                    return (TEnum)Enum.ToObject(typeof(TEnum), number);
                throw new JsonException($"Invalid numeric value '{number}' for enum {typeof(TEnum).Name}.");
            }

            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException($"Unexpected token {reader.TokenType} for enum {typeof(TEnum).Name}.");

            var raw = reader.GetString();
            if (string.IsNullOrWhiteSpace(raw))
                return default;

            var normalized = raw.Replace("_", string.Empty, StringComparison.Ordinal);
            if (Enum.TryParse<TEnum>(normalized, true, out var value))
                return value;

            throw new JsonException($"Invalid value '{raw}' for enum {typeof(TEnum).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        {
            var name = value.ToString();
            if (name.Contains(',', StringComparison.Ordinal))
            {
                var parts = name.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Select(e=>e.ToLowerInvariant());
                writer.WriteStringValue(string.Join('|', parts));
                return;
            }

            writer.WriteStringValue(name.ToLowerInvariant());
        }



        #endregion
    }

    private sealed class NullableEnumConverter<TEnum> : JsonConverter<TEnum?> where TEnum : struct, Enum
    {
        #region Fields

        private static readonly EnumConverter<TEnum> Inner = new();

        #endregion

        #region Methods

        public override TEnum? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Treat null and empty strings as null for nullable enums
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.String)
            {
                var stringValue = reader.GetString();
                if (string.IsNullOrWhiteSpace(stringValue))
                    return null;
            }

            return Inner.Read(ref reader, typeof(TEnum), options);
        }

        public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            Inner.Write(writer, value.Value, options);
        }

        #endregion
    }
}