namespace Newtonsoft.Json;

public sealed class JsonConverterAttribute : Attribute
{
	private readonly Type _converterType; //Field offset: 0x10
	private readonly object[] <ConverterParameters>k__BackingField; //Field offset: 0x18

	public object[] ConverterParameters
	{
		 get { } //Length: 8
	}

	public Type ConverterType
	{
		 get { } //Length: 8
	}

	public JsonConverterAttribute(Type converterType) { }

	public JsonConverterAttribute(Type converterType, object[] converterParameters) { }

	public object[] get_ConverterParameters() { }

	public Type get_ConverterType() { }

}

