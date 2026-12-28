using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SPTushonka.SeasonBackport.AcidGas.Json;

internal interface IAcidValue<T>
{
    T Create();
}

internal abstract class AcidValueConverter<TJson, TValue> : JsonConverter<TValue>
    where TJson : IAcidValue<TValue>
{
    public override TValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<TJson>(ref reader, options).Create();
    }

    public override void Write(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options)
    {
        throw new NotSupportedException();
    }
}
