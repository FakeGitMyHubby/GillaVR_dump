namespace UnityEngineInternal.Input;

[NativeHeader("Modules/Input/Private/InputModuleBindings.h")]
[NativeHeader("Modules/Input/Private/InputInternal.h")]
internal class NativeInputSystem
{
	public static NativeUpdateCallback onUpdate; //Field offset: 0x0
	public static Action<NativeInputUpdateType> onBeforeUpdate; //Field offset: 0x8
	public static Func<NativeInputUpdateType, bool> onShouldRunUpdate; //Field offset: 0x10
	private static Action<int, string> s_OnDeviceDiscoveredCallback; //Field offset: 0x18

	[NativeProperty(IsThreadSafe = True)]
	public static double currentTime
	{
		 get { } //Length: 40
	}

	[NativeProperty(IsThreadSafe = True)]
	public static double currentTimeOffsetToRealtimeSinceStartup
	{
		 get { } //Length: 40
	}

	internal static bool hasDeviceDiscoveredCallback
	{
		 set { } //Length: 60
	}

	[NativeProperty("NormalizeScrollWheelDelta")]
	internal static bool normalizeScrollWheelDelta
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static Action<int, string> onDeviceDiscovered
	{
		 get { } //Length: 88
		 set { } //Length: 152
	}

	internal static bool useImplicitMouseEventScriptCallbacks
	{
		 get { } //Length: 40
	}

	private static NativeInputSystem() { }

	[FreeFunction("AllocateInputDeviceId")]
	public static int AllocateDeviceId() { }

	internal static void DoSendMouseEvents(bool leftButtonPressed, bool wasPressedThisFrame, float posX, float posY) { }

	public static double get_currentTime() { }

	public static double get_currentTimeOffsetToRealtimeSinceStartup() { }

	internal static bool get_normalizeScrollWheelDelta() { }

	public static Action<int, string> get_onDeviceDiscovered() { }

	internal static bool get_useImplicitMouseEventScriptCallbacks() { }

	public static float GetPollingFrequency() { }

	internal static float GetScrollWheelDeltaPerTick() { }

	public static long IOCTL(int deviceId, int code, nint data, int sizeInBytes) { }

	[RequiredByNativeCode]
	internal static void NotifyBeforeUpdate(NativeInputUpdateType updateType) { }

	[RequiredByNativeCode]
	internal static void NotifyDeviceDiscovered(int deviceId, string deviceDescriptor) { }

	[RequiredByNativeCode]
	internal static void NotifyUpdate(NativeInputUpdateType updateType, nint eventBuffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void QueueInputEvent(nint inputEvent) { }

	internal static void set_hasDeviceDiscoveredCallback(bool value) { }

	internal static void set_normalizeScrollWheelDelta(bool value) { }

	public static void set_onDeviceDiscovered(Action<int, string> value) { }

	public static void SetPollingFrequency(float hertz) { }

	[RequiredByNativeCode]
	internal static void ShouldRunUpdate(NativeInputUpdateType updateType, out bool retval) { }

	public static void Update(NativeInputUpdateType updateType) { }

}

