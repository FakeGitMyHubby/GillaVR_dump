namespace Fusion.Sockets;

internal struct NetSequencer
{
	private int _shift; //Field offset: 0x0
	private int _bytes; //Field offset: 0x4
	private ulong _mask; //Field offset: 0x8
	private ulong _sequence; //Field offset: 0x10

	public int Bits
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public int Bytes
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public ulong Sequence
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 112
	}

	public NetSequencer(int bytes) { }

	public int Distance(ulong from, ulong to) { }

	[IsReadOnly]
	public int get_Bits() { }

	[IsReadOnly]
	public int get_Bytes() { }

	[IsReadOnly]
	public ulong get_Sequence() { }

	public ulong Next() { }

	public ulong NextAfter(ulong sequence) { }

	public void Reset() { }

	public void set_Sequence(ulong value) { }

}

