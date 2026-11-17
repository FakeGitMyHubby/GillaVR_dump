namespace Unity.Burst.Intrinsics;

internal class V128DebugView
{
	private v128 m_Value; //Field offset: 0x10

	[DebuggerBrowsable(2)]
	public byte[] Byte
	{
		 get { } //Length: 344
	}

	[DebuggerBrowsable(2)]
	public double[] Double
	{
		 get { } //Length: 120
	}

	[DebuggerBrowsable(2)]
	public float[] Float
	{
		 get { } //Length: 152
	}

	[DebuggerBrowsable(2)]
	public sbyte[] SByte
	{
		 get { } //Length: 344
	}

	[DebuggerBrowsable(2)]
	public int[] SInt
	{
		 get { } //Length: 152
	}

	[DebuggerBrowsable(2)]
	public long[] SLong
	{
		 get { } //Length: 120
	}

	[DebuggerBrowsable(2)]
	public short[] SShort
	{
		 get { } //Length: 216
	}

	[DebuggerBrowsable(2)]
	public uint[] UInt
	{
		 get { } //Length: 152
	}

	[DebuggerBrowsable(2)]
	public ulong[] ULong
	{
		 get { } //Length: 120
	}

	[DebuggerBrowsable(2)]
	public ushort[] UShort
	{
		 get { } //Length: 216
	}

	public V128DebugView(v128 value) { }

	public byte[] get_Byte() { }

	public double[] get_Double() { }

	public float[] get_Float() { }

	public sbyte[] get_SByte() { }

	public int[] get_SInt() { }

	public long[] get_SLong() { }

	public short[] get_SShort() { }

	public uint[] get_UInt() { }

	public ulong[] get_ULong() { }

	public ushort[] get_UShort() { }

}

