namespace UnityEngine;

public class RemoteConfigSettings
{
	internal nint m_Ptr; //Field offset: 0x10
	private Action<bool> Updated; //Field offset: 0x18

	internal static void RemoteConfigSettingsUpdated(RemoteConfigSettings rcs, bool wasLastUpdatedFromServer) { }

}

