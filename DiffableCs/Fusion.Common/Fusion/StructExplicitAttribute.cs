namespace Fusion;

public sealed class StructExplicitAttribute : Attribute
{
	private readonly int <Size>k__BackingField; //Field offset: 0x10
	private int <Pack>k__BackingField; //Field offset: 0x14
	private bool <AllowOversizing>k__BackingField; //Field offset: 0x18
	private bool <EmitWordOffsets>k__BackingField; //Field offset: 0x19
	private string <WordCountName>k__BackingField; //Field offset: 0x20

	public bool AllowOversizing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool EmitWordOffsets
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Pack
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Size
	{
		 get { } //Length: 8
	}

	public string WordCountName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StructExplicitAttribute(int Size) { }

	public bool get_AllowOversizing() { }

	public bool get_EmitWordOffsets() { }

	public int get_Pack() { }

	public int get_Size() { }

	public string get_WordCountName() { }

	public void set_AllowOversizing(bool value) { }

	public void set_EmitWordOffsets(bool value) { }

	public void set_Pack(int value) { }

	public void set_WordCountName(string value) { }

}

