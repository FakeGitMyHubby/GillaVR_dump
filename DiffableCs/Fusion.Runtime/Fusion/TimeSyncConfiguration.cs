namespace Fusion;

public class TimeSyncConfiguration : T
{
	[Flags]
	public enum ReliableDataTransfers : int
	{
		ClientToServer = null,
		ClientToClientWithServerProxy = null,
	}

	public enum Selection : int
	{
		Default = null,
		Custom = null,
	}

	internal const float DEFAULT_MAX_LATE_SNAPSHOTS_PERCENTILE = null; //Field offset: 0x0
	internal const float DEFAULT_REDUNDANT_SNAPSHOTS = null; //Field offset: 0x0
	internal const int DEFAULT_STATE_BUFFER_DELAY_ADDED = null; //Field offset: 0x0
	internal const Unit DEFAULT_STATE_BUFFER_DELAY_ADDED_UNIT = null; //Field offset: 0x0
	internal const float DEFAULT_MAX_LATE_INPUTS_PERCENTILE = null; //Field offset: 0x0
	internal const float DEFAULT_REDUNDANT_INPUTS = null; //Field offset: 0x0
	internal const int DEFAULT_INPUT_BUFFER_DELAY_ADDED = null; //Field offset: 0x0
	internal const Unit DEFAULT_INPUT_BUFFER_DELAY_ADDED_UNIT = null; //Field offset: 0x0
	internal const int DEFAULT_MAX_RESIMS_PER_FRAME = null; //Field offset: 0x0
	internal const int DEFAULT_MINIMUM_INPUT_DELAY = null; //Field offset: 0x0
	internal const Unit DEFAULT_MINIMUM_INPUT_DELAY_UNIT = null; //Field offset: 0x0
	[InlineHelp]
	public Selection StateReceiveBufferSettings; //Field offset: 0x10
	[DrawIf("StateReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0.10000000149011612, 20)]
	[Unit(8)]
	public float MaxLateSnapshots; //Field offset: 0x14
	[DrawIf("StateReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(-1, 10)]
	[Unit(19)]
	public float RedundantSnapshots; //Field offset: 0x18
	[DrawIf("StateReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0, 1000)]
	[Unit(0)]
	public int StateReceiveBufferDelayAdded; //Field offset: 0x1C
	[DrawIf("StateReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	public Unit StateReceiveBufferDelayAddedUnit; //Field offset: 0x20
	[InlineHelp]
	public Selection InputReceiveBufferSettings; //Field offset: 0x24
	[DrawIf("InputReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0.10000000149011612, 20)]
	[Unit(8)]
	public float MaxLateInputs; //Field offset: 0x28
	[DrawIf("InputReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0, 10)]
	[Unit(19)]
	public float RedundantInputs; //Field offset: 0x2C
	[DrawIf("InputReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0, 1000)]
	[Unit(0)]
	public int InputReceiveBufferDelayAdded; //Field offset: 0x30
	[DrawIf("InputReceiveBufferSettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	public Unit InputReceiveBufferDelayAddedUnit; //Field offset: 0x34
	[InlineHelp]
	public Selection InputDelaySettings; //Field offset: 0x38
	[DrawIf("InputDelaySettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[RangeEx(0, 1000)]
	[Unit(0)]
	public int MinimumInputDelay; //Field offset: 0x3C
	[DrawIf("InputDelaySettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	public Unit MinimumInputDelayUnit; //Field offset: 0x40
	[DrawIf("InputDelaySettings", 1, 0, 0, Hide = True)]
	[InlineHelp]
	[ToggleLeft]
	public bool ClientsCanAddInputDelayToLimitResims; //Field offset: 0x44
	[DrawIf("InputDelaySettings", 1, 0, 0, Hide = True)]
	[DrawIf("ClientsCanAddInputDelayToLimitResims", True, 0, 0, Hide = False)]
	[InlineHelp]
	[RangeEx(-1, 1000)]
	[Unit(1)]
	public int ClientMaxResimsPerFrame; //Field offset: 0x48

	public TimeSyncConfiguration() { }

	public void SanityCheck() { }

}

