namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
public class ExpandoObjectConverter : JsonConverter
{

	public override bool CanWrite
	{
		 get { } //Length: 8
	}

	public ExpandoObjectConverter() { }

	public override bool CanConvert(Type objectType) { }

	public override bool get_CanWrite() { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	private object ReadList(JsonReader reader) { }

	private object ReadObject(JsonReader reader) { }

	private object ReadValue(JsonReader reader) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

