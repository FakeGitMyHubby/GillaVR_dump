namespace UnityEngine.InputSystem.XR.Haptics;

public struct HapticCapabilities
{
	private readonly uint <numChannels>k__BackingField; //Field offset: 0x0
	private readonly bool <supportsImpulse>k__BackingField; //Field offset: 0x4
	private readonly bool <supportsBuffer>k__BackingField; //Field offset: 0x5
	private readonly uint <frequencyHz>k__BackingField; //Field offset: 0x8
	private readonly uint <maxBufferSize>k__BackingField; //Field offset: 0xC
	private readonly uint <optimalBufferSize>k__BackingField; //Field offset: 0x10

	public uint frequencyHz
	{
		 get { } //Length: 8
	}

	public uint maxBufferSize
	{
		 get { } //Length: 8
	}

	public uint numChannels
	{
		 get { } //Length: 8
	}

	public uint optimalBufferSize
	{
		 get { } //Length: 8
	}

	public bool supportsBuffer
	{
		 get { } //Length: 8
	}

	public bool supportsImpulse
	{
		 get { } //Length: 8
	}

	public HapticCapabilities(uint numChannels, bool supportsImpulse, bool supportsBuffer, uint frequencyHz, uint maxBufferSize, uint optimalBufferSize) { }

	public HapticCapabilities(uint numChannels, uint frequencyHz, uint maxBufferSize) { }

	public uint get_frequencyHz() { }

	public uint get_maxBufferSize() { }

	public uint get_numChannels() { }

	public uint get_optimalBufferSize() { }

	public bool get_supportsBuffer() { }

	public bool get_supportsImpulse() { }

}

