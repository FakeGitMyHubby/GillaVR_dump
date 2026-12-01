namespace Newtonsoft.Json.Converters;

public class StringEnumConverter : JsonConverter
{
	private NamingStrategy <NamingStrategy>k__BackingField; //Field offset: 0x10
	private bool <AllowIntegerValues>k__BackingField; //Field offset: 0x18

	public bool AllowIntegerValues
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool CamelCaseText
	{
		 get { } //Length: 124
		 set { } //Length: 228
	}

	public NamingStrategy NamingStrategy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StringEnumConverter() { }

	public StringEnumConverter(bool camelCaseText) { }

	public StringEnumConverter(NamingStrategy namingStrategy, bool allowIntegerValues = null) { }

	public StringEnumConverter(Type namingStrategyType) { }

	public StringEnumConverter(Type namingStrategyType, object[] namingStrategyParameters) { }

	public StringEnumConverter(Type namingStrategyType, object[] namingStrategyParameters, bool allowIntegerValues) { }

	public override bool CanConvert(Type objectType) { }

	public bool get_AllowIntegerValues() { }

	public bool get_CamelCaseText() { }

	public NamingStrategy get_NamingStrategy() { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public void set_AllowIntegerValues(bool value) { }

	public void set_CamelCaseText(bool value) { }

	public void set_NamingStrategy(NamingStrategy value) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

