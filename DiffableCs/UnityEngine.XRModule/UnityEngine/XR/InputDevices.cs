namespace UnityEngine.XR;

[NativeConditional("ENABLE_VR")]
[NativeHeader("Modules/XR/Subsystems/Input/Public/XRInputDevices.h")]
[StaticAccessor("XRInputDevices::Get()", 0)]
[UsedByNativeCode]
public class InputDevices
{
	private static List<InputDevice> s_InputDeviceList; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<InputDevice> deviceConnected; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<InputDevice> deviceDisconnected; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<InputDevice> deviceConfigChanged; //Field offset: 0x18

	public static InputDevice GetDeviceAtXRNode(XRNode node) { }

	internal static InputDeviceCharacteristics GetDeviceCharacteristics(ulong deviceId) { }

	internal static string GetDeviceName(ulong deviceId) { }

	private static void GetDeviceName_Injected(ulong deviceId, out ManagedSpanWrapper ret) { }

	public static void GetDevices(List<InputDevice> inputDevices) { }

	private static void GetDevices_Internal(List<InputDevice> inputDevices) { }

	private static void GetDevices_Internal_Injected(ref BlittableListWrapper inputDevices) { }

	public static void GetDevicesWithCharacteristics(InputDeviceCharacteristics desiredCharacteristics, List<InputDevice> inputDevices) { }

	[RequiredByNativeCode]
	private static void InvokeConnectionEvent(ulong deviceId, ConnectionChangeType change) { }

	internal static bool IsDeviceValid(ulong deviceId) { }

	internal static bool SendHapticImpulse(ulong deviceId, uint channel, float amplitude, float duration) { }

	internal static bool TryGetFeatureValue_bool(ulong deviceId, string usage, out bool value) { }

	private static bool TryGetFeatureValue_bool_Injected(ulong deviceId, ref ManagedSpanWrapper usage, out bool value) { }

	internal static bool TryGetFeatureValue_float(ulong deviceId, string usage, out float value) { }

	private static bool TryGetFeatureValue_float_Injected(ulong deviceId, ref ManagedSpanWrapper usage, out float value) { }

	internal static bool TryGetFeatureValue_Quaternionf(ulong deviceId, string usage, out Quaternion value) { }

	private static bool TryGetFeatureValue_Quaternionf_Injected(ulong deviceId, ref ManagedSpanWrapper usage, out Quaternion value) { }

	internal static bool TryGetFeatureValue_Vector2f(ulong deviceId, string usage, out Vector2 value) { }

	private static bool TryGetFeatureValue_Vector2f_Injected(ulong deviceId, ref ManagedSpanWrapper usage, out Vector2 value) { }

	internal static bool TryGetFeatureValue_Vector3f(ulong deviceId, string usage, out Vector3 value) { }

	private static bool TryGetFeatureValue_Vector3f_Injected(ulong deviceId, ref ManagedSpanWrapper usage, out Vector3 value) { }

}

