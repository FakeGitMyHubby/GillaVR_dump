//Type is in global namespace

public class DeserializableListConverter : JsonConverter
{

	[Preserve]
	public DeserializableListConverter() { }

	public override bool CanConvert(Type objectType) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

