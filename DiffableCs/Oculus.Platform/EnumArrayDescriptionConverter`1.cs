//Type is in global namespace

public class EnumArrayDescriptionConverter`1 : JsonConverter
{

	[Preserve]
	public EnumArrayDescriptionConverter`1() { }

	public override bool CanConvert(Type objectType) { }

	private T FromDescription(string description) { }

	private string GetDescription(T value) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

