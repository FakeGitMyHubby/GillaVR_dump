namespace Fusion;

internal struct ClientTimeProviderSettings
{
	public Topologies Topology; //Field offset: 0x0
	public double TimeScaleOffsetMax; //Field offset: 0x8
	public double SampleWindowSeconds; //Field offset: 0x10
	public double OutgoingQuantile; //Field offset: 0x18
	public double IncomingQuantile; //Field offset: 0x20
	public double OutgoingRedundancy; //Field offset: 0x28
	public double IncomingRedundancy; //Field offset: 0x30
	public double OutgoingAddedRaw; //Field offset: 0x38
	public Unit OutgoingAddedUnit; //Field offset: 0x40
	public double IncomingAddedRaw; //Field offset: 0x48
	public Unit IncomingAddedUnit; //Field offset: 0x50
	public int OutgoingSendRate; //Field offset: 0x54
	public int IncomingSendRate; //Field offset: 0x58
	public double OutgoingSendDelta; //Field offset: 0x60
	public double IncomingSendDelta; //Field offset: 0x68
	public int MaxResimulations; //Field offset: 0x70
	public double MinimumInputDelayRaw; //Field offset: 0x78
	public Unit MinimumInputDelayUnit; //Field offset: 0x80
	public int ClientTickRate; //Field offset: 0x84
	public double ClientSimDeltaTime; //Field offset: 0x88
	public int ServerTickRate; //Field offset: 0x90
	public double ServerSimDeltaTime; //Field offset: 0x98

	public double IncomingAdded
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public double MinimumInputDelay
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public double OutgoingAdded
	{
		[IsReadOnly]
		 get { } //Length: 128
	}

	public static ClientTimeProviderSettings Default() { }

	[IsReadOnly]
	public double get_IncomingAdded() { }

	[IsReadOnly]
	public double get_MinimumInputDelay() { }

	[IsReadOnly]
	public double get_OutgoingAdded() { }

}

