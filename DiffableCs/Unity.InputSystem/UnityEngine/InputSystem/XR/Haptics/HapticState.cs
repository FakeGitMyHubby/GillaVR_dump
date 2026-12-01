namespace UnityEngine.InputSystem.XR.Haptics;

public struct HapticState
{
	private uint <samplesQueued>k__BackingField; //Field offset: 0x0
	private uint <samplesAvailable>k__BackingField; //Field offset: 0x4

	public uint samplesAvailable
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public uint samplesQueued
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public HapticState(uint samplesQueued, uint samplesAvailable) { }

	public uint get_samplesAvailable() { }

	public uint get_samplesQueued() { }

	private void set_samplesAvailable(uint value) { }

	private void set_samplesQueued(uint value) { }

}

