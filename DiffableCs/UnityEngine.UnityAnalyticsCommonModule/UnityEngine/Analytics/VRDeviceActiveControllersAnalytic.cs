namespace UnityEngine.Analytics;

public class VRDeviceActiveControllersAnalytic : VRDeviceAnalyticBase
{
	public string[] vr_active_controllers; //Field offset: 0x30

	public VRDeviceActiveControllersAnalytic() { }

	internal static VRDeviceActiveControllersAnalytic CreateVRDeviceActiveControllersAnalytic() { }

}

