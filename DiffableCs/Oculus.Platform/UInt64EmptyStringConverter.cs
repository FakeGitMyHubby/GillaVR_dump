//Type is in global namespace

public class UInt64EmptyStringConverter
{

	[Preserve]
	public UInt64EmptyStringConverter() { }

	public override ulong ReadJson(JsonReader reader, Type objectType, ulong existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, ulong value, JsonSerializer serializer) { }

}

