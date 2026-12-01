namespace UnityEngine.InputSystem.XR.Haptics;

public struct BufferedRumble
{
	private HapticCapabilities <capabilities>k__BackingField; //Field offset: 0x0
	private InputDevice <device>k__BackingField; //Field offset: 0x18

	public HapticCapabilities capabilities
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	private InputDevice device
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BufferedRumble(InputDevice device) { }

	public void EnqueueRumble(byte[] samples) { }

	public HapticCapabilities get_capabilities() { }

	private InputDevice get_device() { }

	private void set_capabilities(HapticCapabilities value) { }

	private void set_device(InputDevice value) { }

}

