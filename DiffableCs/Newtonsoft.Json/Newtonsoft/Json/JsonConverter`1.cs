namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
public abstract class JsonConverter`1 : JsonConverter
{

	protected JsonConverter`1() { }

	public sealed override bool CanConvert(Type objectType) { }

	public sealed override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public abstract T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public sealed override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	public abstract void WriteJson(JsonWriter writer, T value, JsonSerializer serializer) { }

}

