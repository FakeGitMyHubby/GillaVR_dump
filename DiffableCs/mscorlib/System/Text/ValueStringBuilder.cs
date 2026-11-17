namespace System.Text;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct ValueStringBuilder
{
	private char[] _arrayToReturnToPool; //Field offset: 0x0
	private Span<char> _chars; //Field offset: 0x8
	private int _pos; //Field offset: 0x18

	public char Item
	{
		 get { } //Length: 32
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public ValueStringBuilder(Span<char> initialBuffer) { }

	public void Append(char c) { }

	public void Append(string s) { }

	public void Append(char c, int count) { }

	public void Append(char* value, int length) { }

	private void AppendSlow(string s) { }

	public Span<char> AppendSpan(int length) { }

	public void Dispose() { }

	public char get_Item(int index) { }

	public int get_Length() { }

	private void Grow(int requiredAdditionalCapacity) { }

	private void GrowAndAppend(char c) { }

	public override string ToString() { }

	public bool TryCopyTo(Span<char> destination, out int charsWritten) { }

}

