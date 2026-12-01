namespace Fusion.Sockets;

public class ReadBuffer : NativeArray<XrSpatialCapabilityEXT>
{
	private byte[] _buffer; //Field offset: 0x10
	private int _offset; //Field offset: 0x18
	private int _length; //Field offset: 0x1C

	public bool IsEmpty
	{
		 get { } //Length: 32
	}

	public bool IsEOF
	{
		 get { } //Length: 16
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public int Offset
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public ReadBuffer() { }

	public byte Byte() { }

	public double Double() { }

	internal void Fill(Span<byte> data) { }

	public float Float() { }

	public bool get_IsEmpty() { }

	public bool get_IsEOF() { }

	public int get_Length() { }

	public int get_Offset() { }

	public int Int() { }

	public int IntVar() { }

	public long Long() { }

	public long LongVar() { }

	public static ReadOnlySpan<byte> op_Implicit(ReadBuffer buffer) { }

	public T Peek() { }

	private T Read() { }

	public sbyte SByte() { }

	internal void set_Offset(int value) { }

	public short Short() { }

	public short ShortVar() { }

	public void Skip(int bytes) { }

	public void Span(Span<byte> target) { }

	private void System.IDisposable.Dispose() { }

	public uint UInt() { }

	public uint UIntVar() { }

	public ulong ULong() { }

	public ulong ULongVar() { }

	private int Use(int size) { }

	public ushort UShort() { }

	public ushort UShortVar() { }

}

