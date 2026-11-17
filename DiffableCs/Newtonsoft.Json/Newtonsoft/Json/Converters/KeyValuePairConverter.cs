namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
public class KeyValuePairConverter : JsonConverter
{
	private const string KeyName = null; //Field offset: 0x0
	private const string ValueName = null; //Field offset: 0x0
	private static readonly ThreadSafeStore<Type, ReflectionObject> ReflectionObjectPerType; //Field offset: 0x0

	private static KeyValuePairConverter() { }

	public KeyValuePairConverter() { }

	public override bool CanConvert(Type objectType) { }

	private static ReflectionObject InitializeReflectionObject(Type t) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

