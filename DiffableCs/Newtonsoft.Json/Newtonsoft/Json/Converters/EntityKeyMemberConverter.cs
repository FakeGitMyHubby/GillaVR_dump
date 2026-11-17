namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
public class EntityKeyMemberConverter : JsonConverter
{
	private const string EntityKeyMemberFullTypeName = null; //Field offset: 0x0
	private const string KeyPropertyName = null; //Field offset: 0x0
	private const string TypePropertyName = null; //Field offset: 0x0
	private const string ValuePropertyName = null; //Field offset: 0x0
	[Nullable(2)]
	private static ReflectionObject _reflectionObject; //Field offset: 0x0

	public EntityKeyMemberConverter() { }

	public override bool CanConvert(Type objectType) { }

	private static void EnsureReflectionObject(Type objectType) { }

	private static void ReadAndAssertProperty(JsonReader reader, string propertyName) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

