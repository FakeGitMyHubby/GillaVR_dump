namespace Fusion.Sockets;

internal class WriteBuffer : NativeArray<XrSpatialEntityTrackingStateEXT>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<byte> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <SetupEncryption>b__17_0(byte b) { }

	}

	private int _offset; //Field offset: 0x10
	private byte[] _buffer; //Field offset: 0x18

	public byte[] Buffer
	{
		 get { } //Length: 8
	}

	public int Capacity
	{
		 get { } //Length: 24
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public int Offset
	{
		 get { } //Length: 8
	}

	public WriteBuffer() { }

	public void Byte(byte value) { }

	public void Double(double value) { }

	public void Float(float value) { }

	public byte[] get_Buffer() { }

	public int get_Capacity() { }

	public int get_Length() { }

	public int get_Offset() { }

	public ResetPoint GetResetPoint() { }

	public Span<byte> GetSpan(int offset, int length) { }

	public void Int(int value) { }

	public void IntVar(int value) { }

	public void Long(long value) { }

	public void LongVar(long value) { }

	public void Reset() { }

	public void Sbyte(sbyte value) { }

	public void Short(short value) { }

	public void ShortVar(short value) { }

	public void Span(Span<byte> data) { }

	private void System.IDisposable.Dispose() { }

	public void UInt(uint value) { }

	public void UIntVar(uint value) { }

	public void ULong(ulong value) { }

	public void ULongVar(ulong value) { }

	private int Use(int length) { }

	public void UShort(ushort value) { }

	public void UShortVar(ushort value) { }

	private void Write(T value) { }

}

