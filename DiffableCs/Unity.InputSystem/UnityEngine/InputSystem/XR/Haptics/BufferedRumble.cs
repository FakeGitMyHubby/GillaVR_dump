namespace UnityEngine.InputSystem.XR.Haptics;

public struct BufferedRumble
{
	[CompilerGenerated]
	private HapticCapabilities <capabilities>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private InputDevice <device>k__BackingField; //Field offset: 0x18

	public HapticCapabilities capabilities
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	private InputDevice device
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BufferedRumble(InputDevice device) { }

	public void EnqueueRumble(byte[] samples) { }

	[CompilerGenerated]
	[IsReadOnly]
	public HapticCapabilities get_capabilities() { }

	[CompilerGenerated]
	[IsReadOnly]
	private InputDevice get_device() { }

	[CompilerGenerated]
	private void set_capabilities(HapticCapabilities value) { }

	[CompilerGenerated]
	private void set_device(InputDevice value) { }

}

