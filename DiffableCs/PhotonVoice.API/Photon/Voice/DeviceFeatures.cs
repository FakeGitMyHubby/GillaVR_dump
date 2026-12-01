namespace Photon.Voice;

public class DeviceFeatures
{
	internal static DeviceFeatures Default; //Field offset: 0x0
	private CameraFacing <CameraFacing>k__BackingField; //Field offset: 0x10

	public CameraFacing CameraFacing
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static DeviceFeatures() { }

	public DeviceFeatures() { }

	public DeviceFeatures(CameraFacing facing) { }

	public CameraFacing get_CameraFacing() { }

	private void set_CameraFacing(CameraFacing value) { }

}

