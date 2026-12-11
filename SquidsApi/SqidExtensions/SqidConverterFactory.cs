using System.Text.Json;
using System.Text.Json.Serialization;
using Sqids;

[AttributeUsage(AttributeTargets.Property)]
public class SqidAttribute : Attribute { }

/// <summary>
/// JsonConverterFactory for properties marked with [Sqid] attribute, to automatically encode/decode 
/// the integer ID to/from Sqid string during JSON serialization/deserialization.
/// </summary>
public class SqidConverterFactory : JsonConverterFactory
{
    private readonly SqidsEncoder<int> _sqids;

    public SqidConverterFactory(SqidsEncoder<int> sqids)
    {
        _sqids = sqids;
    }

    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert == typeof(int)
            || typeToConvert == typeof(int?)
            || typeToConvert == typeof(List<int>)
            || typeToConvert == typeof(IEnumerable<int>)
            || typeToConvert == typeof(int[]);
    }

    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        if (typeToConvert == typeof(int))
            return new IntSqidConverter(_sqids);

        if (typeToConvert == typeof(int?))
            return new NullableIntSqidConverter(_sqids);

        if (typeToConvert == typeof(List<int>) || typeToConvert == typeof(IEnumerable<int>))
            return new ListIntSqidConverter(_sqids);

        if (typeToConvert == typeof(int[]))
            return new ArrayIntSqidConverter(_sqids);

        throw new NotSupportedException($"Không hỗ trợ kiểu {typeToConvert}");
    }

    // Hàm giải mã dùng chung kèm kiểm tra tính hợp lệ (Canonical check)
    private static int DecodeStrict(SqidsEncoder<int> sqids, string? hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new JsonException("ID không được để trống.");

        var decoded = sqids.Decode(hash);
        if (decoded.Count != 1 || sqids.Encode(decoded[0]) != hash)
            throw new JsonException($"ID '{hash}' không hợp lệ.");

        return decoded[0];
    }

    // 1. Xử lý cho int
    private class IntSqidConverter(SqidsEncoder<int> sqids) : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => DecodeStrict(sqids, reader.GetString());

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
            => writer.WriteStringValue(sqids.Encode(value));
    }

    // 2. Xử lý cho int? (Cho phép null)
    private class NullableIntSqidConverter(SqidsEncoder<int> sqids) : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            var hash = reader.GetString();
            return string.IsNullOrWhiteSpace(hash) ? null : DecodeStrict(sqids, hash);
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteStringValue(sqids.Encode(value.Value));
            else
                writer.WriteNullValue();
        }
    }

    // 3. Xử lý cho List<int> và IEnumerable<int>
    private class ListIntSqidConverter(SqidsEncoder<int> sqids) : JsonConverter<List<int>>
    {
        public override List<int> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return [];
            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Dữ liệu phải là một mảng.");

            var list = new List<int>();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                list.Add(DecodeStrict(sqids, reader.GetString()));
            }
            return list;
        }

        public override void Write(Utf8JsonWriter writer, List<int> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (var id in value)
            {
                writer.WriteStringValue(sqids.Encode(id));
            }
            writer.WriteEndArray();
        }
    }

    // 4. Xử lý cho mảng int[]
    private class ArrayIntSqidConverter(SqidsEncoder<int> sqids) : JsonConverter<int[]>
    {
        private readonly ListIntSqidConverter _listConverter = new(sqids);

        public override int[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => [.. _listConverter.Read(ref reader, typeof(List<int>), options)];

        public override void Write(Utf8JsonWriter writer, int[] value, JsonSerializerOptions options)
            => _listConverter.Write(writer, [.. value], options);
    }
}