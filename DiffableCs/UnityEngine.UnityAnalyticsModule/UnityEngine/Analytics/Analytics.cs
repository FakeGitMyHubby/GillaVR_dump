namespace UnityEngine.Analytics;

[NativeHeader("Modules/UnityAnalyticsCommon/Public/UnityAnalyticsCommon.h")]
[NativeHeader("Modules/UnityAnalytics/Public/Events/UserCustomEvent.h")]
[NativeHeader("Modules/UnityAnalytics/Public/UnityAnalytics.h")]
[NativeHeader("Modules/UnityConnect/UnityConnectSettings.h")]
public static class Analytics
{

	[NativeMethod(IsThreadSafe = True)]
	internal static bool IsInitialized() { }

	public static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey = null, string prefix = null) { }

	private static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo) { }

	[StaticAccessor("GetUnityAnalytics()", 0)]
	internal static AnalyticsResult RegisterEventWithLimit(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo, bool notifyServer) { }

	private static AnalyticsResult RegisterEventWithLimit_Injected(ref ManagedSpanWrapper eventName, int maxEventPerHour, int maxItems, ref ManagedSpanWrapper vendorKey, int ver, ref ManagedSpanWrapper prefix, ref ManagedSpanWrapper assemblyInfo, bool notifyServer) { }

	public static AnalyticsResult SendEvent(string eventName, object parameters, int ver = null, string prefix = null) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("GetUnityAnalytics()", 0)]
	internal static AnalyticsResult SendEventWithLimit(string eventName, object parameters, int ver, string prefix) { }

	private static AnalyticsResult SendEventWithLimit_Injected(ref ManagedSpanWrapper eventName, object parameters, int ver, ref ManagedSpanWrapper prefix) { }

}

