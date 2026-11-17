namespace UnityEngine;

[NativeHeader("UnityAnalyticsScriptingClasses.h")]
[NativeHeader("Modules/UnityAnalytics/RemoteSettings/RemoteSettings.h")]
public static class RemoteSettings
{
	[CompilerGenerated]
	private static UpdatedEventHandler Updated; //Field offset: 0x0
	[CompilerGenerated]
	private static Action BeforeFetchFromServer; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<bool, bool, int> Completed; //Field offset: 0x10

	[RequiredByNativeCode]
	internal static void RemoteSettingsBeforeFetchFromServer() { }

	[RequiredByNativeCode]
	internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response) { }

	[RequiredByNativeCode]
	internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer) { }

}

