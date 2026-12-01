namespace UnityEngine.Analytics;

internal class UaaLApplicationLaunchAnalytic : AnalyticsEventBase
{
	public int launch_type; //Field offset: 0x2C
	public int launch_process_type; //Field offset: 0x30

	public UaaLApplicationLaunchAnalytic() { }

	public static UaaLApplicationLaunchAnalytic CreateUaaLApplicationLaunchAnalytic() { }

}

