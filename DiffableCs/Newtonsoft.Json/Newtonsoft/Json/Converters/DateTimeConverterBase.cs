namespace Newtonsoft.Json.Converters;

public abstract class DateTimeConverterBase : JsonConverter
{

	protected DateTimeConverterBase() { }

	[NullableContext(1)]
	public override bool CanConvert(Type objectType) { }

}

