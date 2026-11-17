namespace UnityEngine.XR.OpenXR.Features.Extensions.PerformanceSettings;

public struct PerformanceChangeNotification
{
	public PerformanceDomain domain; //Field offset: 0x0
	public PerformanceSubDomain subDomain; //Field offset: 0x4
	public PerformanceNotificationLevel fromLevel; //Field offset: 0x8
	public PerformanceNotificationLevel toLevel; //Field offset: 0xC

}

