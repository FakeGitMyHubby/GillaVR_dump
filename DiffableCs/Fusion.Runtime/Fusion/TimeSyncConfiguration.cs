namespace Fusion;

public class TimeSyncConfiguration : InputControl<Vector3>
{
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
	public Selection StateReceiveBufferSettings; //Field offset: 0x10
	public float MaxLateSnapshots; //Field offset: 0x14
	public float RedundantSnapshots; //Field offset: 0x18
	public int StateReceiveBufferDelayAdded; //Field offset: 0x1C
	public Unit StateReceiveBufferDelayAddedUnit; //Field offset: 0x20
	public Selection InputReceiveBufferSettings; //Field offset: 0x24
	public float MaxLateInputs; //Field offset: 0x28
	public float RedundantInputs; //Field offset: 0x2C
	public int InputReceiveBufferDelayAdded; //Field offset: 0x30
	public Unit InputReceiveBufferDelayAddedUnit; //Field offset: 0x34
	public Selection InputDelaySettings; //Field offset: 0x38
	public int MinimumInputDelay; //Field offset: 0x3C
	public Unit MinimumInputDelayUnit; //Field offset: 0x40
	public bool ClientsCanAddInputDelayToLimitResims; //Field offset: 0x44
	public int ClientMaxResimsPerFrame; //Field offset: 0x48

	public TimeSyncConfiguration() { }

	public void SanityCheck() { }

}

