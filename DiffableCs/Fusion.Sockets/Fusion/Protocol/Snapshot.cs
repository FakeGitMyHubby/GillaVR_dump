namespace Fusion.Protocol;

internal class Snapshot : Message
{
	private int <Tick>k__BackingField; //Field offset: 0x28
	private uint <NetworkID>k__BackingField; //Field offset: 0x2C
	private SnapshotType <SnapshotType>k__BackingField; //Field offset: 0x30
	private int <TotalSize>k__BackingField; //Field offset: 0x34
	private byte[] <Data>k__BackingField; //Field offset: 0x38
	private ulong <CRC>k__BackingField; //Field offset: 0x40

	private ulong CRC
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] Data
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public override bool IsValid
	{
		 get { } //Length: 60
	}

	public uint NetworkID
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public SnapshotType SnapshotType
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Tick
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int TotalSize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Snapshot(int tick, uint networkID, SnapshotType snapshotType, int snapshotSize, byte[] data, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	public Snapshot() { }

	public override Message Clone() { }

	private static ulong ComputeCRC(byte[] data, int length) { }

	private ulong get_CRC() { }

	public byte[] get_Data() { }

	public override bool get_IsValid() { }

	public uint get_NetworkID() { }

	public SnapshotType get_SnapshotType() { }

	public int get_Tick() { }

	public int get_TotalSize() { }

	protected override void SerializeProtected(BitStream stream) { }

	private void set_CRC(ulong value) { }

	private void set_Data(byte[] value) { }

	private void set_NetworkID(uint value) { }

	private void set_SnapshotType(SnapshotType value) { }

	private void set_Tick(int value) { }

	private void set_TotalSize(int value) { }

	public override string ToString() { }

}

