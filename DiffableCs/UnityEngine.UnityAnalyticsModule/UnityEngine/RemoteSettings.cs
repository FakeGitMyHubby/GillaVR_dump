namespace UnityEngine;

public static class RemoteSettings
{
	private static UpdatedEventHandler Updated; //Field offset: 0x0
	private static Action BeforeFetchFromServer; //Field offset: 0x8
	private static Action<bool, bool, int> Completed; //Field offset: 0x10

	internal static void RemoteSettingsBeforeFetchFromServer() { }

	internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response) { }

	internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer) { }

}

