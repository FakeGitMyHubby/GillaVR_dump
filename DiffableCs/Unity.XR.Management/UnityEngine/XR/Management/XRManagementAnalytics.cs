namespace UnityEngine.XR.Management;

internal static class XRManagementAnalytics
{
	private struct BuildEvent : IEquatable<MaterialEffectPlayable>
	{
		public string buildGuid; //Field offset: 0x0
		public string buildTarget; //Field offset: 0x8
		public string buildTargetGroup; //Field offset: 0x10
		public string[] assigned_loaders; //Field offset: 0x18

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private const int kMaxEventsPerHour = null; //Field offset: 0x0
	private const int kMaxNumberOfElements = null; //Field offset: 0x0
	private const string kVendorKey = null; //Field offset: 0x0
	private const string kEventBuild = null; //Field offset: 0x0
	private static bool s_Initialized; //Field offset: 0x0

	private static bool Initialize() { }

}

