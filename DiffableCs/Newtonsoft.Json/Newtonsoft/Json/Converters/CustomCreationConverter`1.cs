namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
public abstract class CustomCreationConverter`1 : JsonConverter
{

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	protected CustomCreationConverter`1() { }

	public override bool CanConvert(Type objectType) { }

	public abstract T Create(Type objectType) { }

	public override bool get_CanWrite() { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

