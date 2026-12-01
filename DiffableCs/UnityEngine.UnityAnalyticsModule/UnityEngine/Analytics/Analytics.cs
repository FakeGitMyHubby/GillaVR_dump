namespace UnityEngine.Analytics;

public static class Analytics
{

	internal static bool IsInitialized() { }

	public static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey = null, string prefix = null) { }

	private static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo) { }

	internal static AnalyticsResult RegisterEventWithLimit(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo, bool notifyServer) { }

	private static AnalyticsResult RegisterEventWithLimit_Injected(ref ManagedSpanWrapper eventName, int maxEventPerHour, int maxItems, ref ManagedSpanWrapper vendorKey, int ver, ref ManagedSpanWrapper prefix, ref ManagedSpanWrapper assemblyInfo, bool notifyServer) { }

	public static AnalyticsResult SendEvent(string eventName, object parameters, int ver = null, string prefix = null) { }

	internal static AnalyticsResult SendEventWithLimit(string eventName, object parameters, int ver, string prefix) { }

	private static AnalyticsResult SendEventWithLimit_Injected(ref ManagedSpanWrapper eventName, object parameters, int ver, ref ManagedSpanWrapper prefix) { }

}

