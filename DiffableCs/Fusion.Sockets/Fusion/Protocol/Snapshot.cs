namespace Fusion.Protocol;

internal class Snapshot : Message
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <Tick>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private uint <NetworkID>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private SnapshotType <SnapshotType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <TotalSize>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private byte[] <Data>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ulong <CRC>k__BackingField; //Field offset: 0x40

	private ulong CRC
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override bool IsValid
	{
		 get { } //Length: 60
	}

	public uint NetworkID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SnapshotType SnapshotType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int Tick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int TotalSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Snapshot(int tick, uint networkID, SnapshotType snapshotType, int snapshotSize, byte[] data, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	public Snapshot() { }

	public override Message Clone() { }

	private static ulong ComputeCRC(byte[] data, int length) { }

	[CompilerGenerated]
	private ulong get_CRC() { }

	[CompilerGenerated]
	public byte[] get_Data() { }

	public override bool get_IsValid() { }

	[CompilerGenerated]
	public uint get_NetworkID() { }

	[CompilerGenerated]
	public SnapshotType get_SnapshotType() { }

	[CompilerGenerated]
	public int get_Tick() { }

	[CompilerGenerated]
	public int get_TotalSize() { }

	protected override void SerializeProtected(BitStream stream) { }

	[CompilerGenerated]
	private void set_CRC(ulong value) { }

	[CompilerGenerated]
	private void set_Data(byte[] value) { }

	[CompilerGenerated]
	private void set_NetworkID(uint value) { }

	[CompilerGenerated]
	private void set_SnapshotType(SnapshotType value) { }

	[CompilerGenerated]
	private void set_Tick(int value) { }

	[CompilerGenerated]
	private void set_TotalSize(int value) { }

	public override string ToString() { }

}

