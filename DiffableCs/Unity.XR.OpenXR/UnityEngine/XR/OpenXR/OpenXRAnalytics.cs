namespace UnityEngine.XR.OpenXR;

internal static class OpenXRAnalytics
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<int, ColorSubmissionModeGroup> <>9__47_0; //Field offset: 0x8
		public static Func<ColorSubmissionModeGroup, int> <>9__48_0; //Field offset: 0x10
		public static Func<ColorSubmissionModeGroup, int> <>9__64_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <ApplyRenderSettings>b__64_0(ColorSubmissionModeGroup e) { }

		internal ColorSubmissionModeGroup <get_colorSubmissionModes>b__47_0(int i) { }

		internal int <set_colorSubmissionModes>b__48_0(ColorSubmissionModeGroup e) { }

	}

	private struct InitializeEvent : T
	{
		public bool success; //Field offset: 0x0
		public string runtime; //Field offset: 0x8
		public string runtime_version; //Field offset: 0x10
		public string plugin_version; //Field offset: 0x18
		public string api_version; //Field offset: 0x20
		public string[] available_extensions; //Field offset: 0x28
		public string[] enabled_extensions; //Field offset: 0x30
		public string[] enabled_features; //Field offset: 0x38
		public string[] failed_features; //Field offset: 0x40

	}

	[AnalyticInfo("openxr_initialize", "unity.openxr", 1, 1000, 1000)]
	private class XrInitializeAnalytic : IComparable<FixedList128Bytes<T>>
	{
		private Nullable<InitializeEvent> data; //Field offset: 0x10

		public XrInitializeAnalytic(InitializeEvent data) { }

		public bool TryGatherData(out IData data, out Exception error) { }

	}

	private const int kMaxEventsPerHour = null; //Field offset: 0x0
	private const int kMaxNumberOfElements = null; //Field offset: 0x0
	private const string kVendorKey = null; //Field offset: 0x0
	private const string kEventInitialize = null; //Field offset: 0x0
	private static bool s_Initialized; //Field offset: 0x0

	private static InitializeEvent CreateInitializeEvent(bool success) { }

	private static bool Initialize() { }

	public static void SendInitializeEvent(bool success) { }

	private static void SendPlayerAnalytics(InitializeEvent data) { }

}

