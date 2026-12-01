namespace Fusion.Protocol;

internal class DummyTrafficSync : Message
{
	internal const int DummySendIntervalMax = null; //Field offset: 0x0
	internal const int DummySendIntervalMin = null; //Field offset: 0x0
	internal const int DummySizeMax = null; //Field offset: 0x0
	internal const int DummySizeMin = null; //Field offset: 0x0
	private int <SendInterval>k__BackingField; //Field offset: 0x28
	private int <Size>k__BackingField; //Field offset: 0x2C

	public override bool IsValid
	{
		 get { } //Length: 72
	}

	public int SendInterval
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Size
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DummyTrafficSync() { }

	public DummyTrafficSync(int sendInterval, int size, ProtocolMessageVersion protocolVersion = null, Version serializationVersion = null) { }

	public override bool get_IsValid() { }

	public int get_SendInterval() { }

	public int get_Size() { }

	protected override void SerializeProtected(BitStream stream) { }

	private void set_SendInterval(int value) { }

	private void set_Size(int value) { }

	public override string ToString() { }

}

