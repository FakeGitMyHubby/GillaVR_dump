namespace Newtonsoft.Json.Bson;

internal abstract class BsonToken
{
	private BsonToken <Parent>k__BackingField; //Field offset: 0x10
	private int <CalculatedSize>k__BackingField; //Field offset: 0x18

	public int CalculatedSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BsonToken Parent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public abstract BsonType Type
	{
		 get { } //Length: 0
	}

	protected BsonToken() { }

	public int get_CalculatedSize() { }

	public BsonToken get_Parent() { }

	public abstract BsonType get_Type() { }

	public void set_CalculatedSize(int value) { }

	public void set_Parent(BsonToken value) { }

}

