namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(2)]
internal struct StringBuffer
{
	private char[] _buffer; //Field offset: 0x0
	private int _position; //Field offset: 0x8

	public char[] InternalBuffer
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public int Position
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StringBuffer(IArrayPool<char> bufferPool, int initalSize) { }

	[NullableContext(1)]
	private StringBuffer(char[] buffer) { }

	public void Append(IArrayPool<char> bufferPool, char value) { }

	[NullableContext(1)]
	public void Append(IArrayPool<char> bufferPool, char[] buffer, int startIndex, int count) { }

	public void Clear(IArrayPool<char> bufferPool) { }

	private void EnsureSize(IArrayPool<char> bufferPool, int appendLength) { }

	public char[] get_InternalBuffer() { }

	public bool get_IsEmpty() { }

	public int get_Position() { }

	public void set_Position(int value) { }

	[NullableContext(1)]
	public override string ToString() { }

	[NullableContext(1)]
	public string ToString(int start, int length) { }

}

