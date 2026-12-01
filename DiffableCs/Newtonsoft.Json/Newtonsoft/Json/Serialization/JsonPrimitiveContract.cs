namespace Newtonsoft.Json.Serialization;

public class JsonPrimitiveContract : JsonContract
{
	private static readonly Dictionary<Type, ReadType> ReadTypeMap; //Field offset: 0x0
	private PrimitiveTypeCode <TypeCode>k__BackingField; //Field offset: 0x8C

	internal PrimitiveTypeCode TypeCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static JsonPrimitiveContract() { }

	public JsonPrimitiveContract(Type underlyingType) { }

	internal PrimitiveTypeCode get_TypeCode() { }

	internal void set_TypeCode(PrimitiveTypeCode value) { }

}

