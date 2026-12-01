namespace Newtonsoft.Json.Bson;

internal class BsonRegex : BsonToken
{
	private BsonString <Pattern>k__BackingField; //Field offset: 0x20
	private BsonString <Options>k__BackingField; //Field offset: 0x28

	public BsonString Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BsonString Pattern
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override BsonType Type
	{
		 get { } //Length: 8
	}

	public BsonRegex(string pattern, string options) { }

	public BsonString get_Options() { }

	public BsonString get_Pattern() { }

	public override BsonType get_Type() { }

	public void set_Options(BsonString value) { }

	public void set_Pattern(BsonString value) { }

}

