namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct OpenXRResultStatus : T, List<StatisticColumn>, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OpenXRInteractionFeature, bool> <>9__9_0; //Field offset: 0x8
		public static Func<OpenXRInteractionFeature, bool> <>9__9_1; //Field offset: 0x10
		public static Func<OpenXRInteractionFeature, bool> <>9__9_2; //Field offset: 0x18
		public static Func<DeviceConfig, string> <>9__11_0; //Field offset: 0x20
		public static Func<ActionBinding, bool> <>9__11_1; //Field offset: 0x28
		public static Func<ActionBinding, IEnumerable<string>> <>9__11_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <AttachActionSets>b__9_0(OpenXRInteractionFeature f) { }

		internal bool <AttachActionSets>b__9_1(OpenXRInteractionFeature f) { }

		internal bool <AttachActionSets>b__9_2(OpenXRInteractionFeature f) { }

		internal string <CreateActions>b__11_0(DeviceConfig d) { }

		internal bool <CreateActions>b__11_1(ActionBinding b) { }

		internal IEnumerable<string> <CreateActions>b__11_2(ActionBinding b) { }

	}

	private readonly StatusCode <statusCode>k__BackingField; //Field offset: 0x0
	private readonly XrResult <nativeStatusCode>k__BackingField; //Field offset: 0x4

	public XrResult nativeStatusCode
	{
		 get { } //Length: 8
	}

	public StatusCode statusCode
	{
		 get { } //Length: 8
	}

	public static OpenXRResultStatus unqualifiedSuccess
	{
		 get { } //Length: 8
	}

	public OpenXRResultStatus(StatusCode statusCode) { }

	public OpenXRResultStatus(XrResult nativeStatusCode) { }

	public OpenXRResultStatus(StatusCode statusCode, XrResult nativeStatusCode) { }

	public int CompareTo(OpenXRResultStatus other) { }

	public bool Equals(OpenXRResultStatus other) { }

	public bool Equals(XrResult other) { }

	public XrResult get_nativeStatusCode() { }

	public StatusCode get_statusCode() { }

	public static OpenXRResultStatus get_unqualifiedSuccess() { }

	public bool IsError() { }

	public bool IsSuccess() { }

	public bool IsUnqualifiedSuccess() { }

	public static bool op_Implicit(OpenXRResultStatus status) { }

	public override string ToString() { }

}

