namespace Newtonsoft.Json.Converters;

public class UnixDateTimeConverter : DateTimeConverterBase
{
	internal static readonly DateTime UnixEpoch; //Field offset: 0x0
	private bool <AllowPreEpoch>k__BackingField; //Field offset: 0x10

	public bool AllowPreEpoch
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static UnixDateTimeConverter() { }

	public UnixDateTimeConverter() { }

	public UnixDateTimeConverter(bool allowPreEpoch) { }

	public bool get_AllowPreEpoch() { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public void set_AllowPreEpoch(bool value) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

