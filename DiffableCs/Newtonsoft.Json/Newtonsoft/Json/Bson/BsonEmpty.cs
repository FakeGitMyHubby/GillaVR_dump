namespace Newtonsoft.Json.Bson;

internal class BsonEmpty : BsonToken
{
	public static readonly BsonToken Null; //Field offset: 0x0
	public static readonly BsonToken Undefined; //Field offset: 0x8
	private readonly BsonType <Type>k__BackingField; //Field offset: 0x1C

	public override BsonType Type
	{
		 get { } //Length: 8
	}

	private static BsonEmpty() { }

	private BsonEmpty(BsonType type) { }

	public override BsonType get_Type() { }

}

