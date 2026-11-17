namespace Newtonsoft.Json.Utilities;

[DefaultMember("Item")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct StringReference
{
	private readonly char[] _chars; //Field offset: 0x0
	private readonly int _startIndex; //Field offset: 0x8
	private readonly int _length; //Field offset: 0xC

	public char[] Chars
	{
		 get { } //Length: 8
	}

	public char Item
	{
		 get { } //Length: 48
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public int StartIndex
	{
		 get { } //Length: 8
	}

	public StringReference(char[] chars, int startIndex, int length) { }

	public char[] get_Chars() { }

	public char get_Item(int i) { }

	public int get_Length() { }

	public int get_StartIndex() { }

	public override string ToString() { }

}

