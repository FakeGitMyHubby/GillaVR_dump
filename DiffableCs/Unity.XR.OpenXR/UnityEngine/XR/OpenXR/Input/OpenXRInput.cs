namespace UnityEngine.XR.OpenXR.Input;

public static class OpenXRInput
{
	[CompilerGenerated]
	private sealed class <RestartCoroutine>d__36 : T, IComparable<FixedList32Bytes<T>>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool shouldShutdown; //Field offset: 0x20
		public OpenXRRestarter <>4__this; //Field offset: 0x28
		public bool shouldRestart; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <RestartCoroutine>d__36(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct GetInternalDeviceIdCommand : IComparable<FixedList32Bytes<T>>
	{
		private const int k_BaseCommandSizeSize = null; //Field offset: 0x0
		private const int k_Size = null; //Field offset: 0x0
		private InputDeviceCommand baseCommand; //Field offset: 0x0
		public readonly uint deviceId; //Field offset: 0x8

		private static FourCC Type
		{
			 get { } //Length: 48
		}

		public FourCC typeStatic
		{
			 get { } //Length: 48
		}

		public static GetInternalDeviceIdCommand Create() { }

		private static FourCC get_Type() { }

		public FourCC get_typeStatic() { }

	}

	[Flags]
	public enum InputSourceNameFlags : int
	{
		UserPath = null,
		InteractionProfile = null,
		Component = null,
		All = null,
	}

	internal struct SerializedBinding
	{
		public ulong actionId; //Field offset: 0x0
		public string path; //Field offset: 0x8

	}

	private struct SerializedGuid
	{
		public Guid guid; //Field offset: 0x0
		public ulong ulong1; //Field offset: 0x0
		public ulong ulong2; //Field offset: 0x8

	}

	private static readonly Dictionary<string, ActionType> ExpectedControlTypeToActionType; //Field offset: 0x0
	private const string s_devicePoseActionName = null; //Field offset: 0x0
	private const string s_pointerActionName = null; //Field offset: 0x0
	private const string Library = null; //Field offset: 0x0
	private static readonly Dictionary<string, string> kVirtualControlMap; //Field offset: 0x8

	private static OpenXRInput() { }

	internal static void AttachActionSets() { }

	private static bool CreateActions(List<ActionMapConfig> actionMaps, Dictionary<string, List<SerializedBinding>> interactionProfiles) { }

	public static ulong GetActionHandle(InputAction inputAction, InputDevice inputDevice = null) { }

	public static ulong GetActionHandle(InputDevice device, string usageName) { }

	public static ulong GetActionHandle(InputDevice device, InputFeatureUsage usage) { }

	private static string GetActionHandleName(InputControl control) { }

	public static bool GetActionIsActive(InputAction inputAction) { }

	public static bool GetActionIsActive(InputDevice device, string usageName) { }

	public static bool GetActionIsActive(InputDevice device, InputFeatureUsage usage) { }

	private static uint GetDeviceId(InputDevice inputDevice) { }

	private static uint GetDeviceId(InputDevice inputDevice) { }

	internal static bool Internal_AttachActionSets() { }

	private static ulong Internal_CreateAction(ulong actionSetId, string name, string localizedName, uint actionType, SerializedGuid guid, string[] userPaths, uint userPathCount, bool isAdditive, string[] usages, uint usageCount) { }

	private static ulong Internal_CreateActionSet(string name, string localizedName, SerializedGuid guid) { }

	private static ulong Internal_GetActionId(uint deviceId, string name) { }

	private static ulong Internal_GetActionIdNoISX(uint deviceId, string usageName) { }

	private static bool Internal_GetActionIsActive(uint deviceId, string name) { }

	private static bool Internal_GetActionIsActiveNoISX(uint deviceId, string name) { }

	private static uint Internal_GetDeviceId(InputDeviceCharacteristics characteristics, string name) { }

	private static ulong Internal_RegisterDeviceDefinition(string userPath, string interactionProfile, bool isAdditive, uint characteristics, string name, string manufacturer, string serialNumber) { }

	private static void Internal_SendHapticImpulse(uint deviceId, ulong actionId, float amplitude, float frequency, float duration) { }

	private static void Internal_SendHapticImpulseNoISX(uint deviceId, float amplitude, float frequency, float duration) { }

	private static void Internal_SetDpadBindingCustomValues(bool isLeft, float forceThreshold, float forceThresholdReleased, float centerRegion, float wedgeAngle, bool isSticky) { }

	private static void Internal_StopHaptics(uint deviceId, ulong actionId) { }

	private static void Internal_StopHapticsNoISX(uint deviceId) { }

	internal static bool Internal_SuggestBindings(string interactionProfile, SerializedBinding[] serializedBindings, uint serializedBindingCount) { }

	internal static bool Internal_TryGetInputSourceName(uint deviceId, ulong actionId, uint index, uint flags, out string outName) { }

	private static bool Internal_TryGetInputSourceNamePtr(uint deviceId, ulong actionId, uint index, uint flags, out nint outName) { }

	private static bool Internal_TrySetControllerLateLatchAction(uint deviceId, ulong actionId) { }

	private static bool RegisterDevices(List<ActionMapConfig> actionMaps, bool isAdditive) { }

	internal static void RegisterLayouts() { }

	private static char SanitizeCharForOpenXRPath(char c) { }

	private static string SanitizeStringForOpenXRPath(string input) { }

	public static void SendHapticImpulse(InputActionReference actionRef, float amplitude, float duration, InputDevice inputDevice = null) { }

	public static void SendHapticImpulse(InputActionReference actionRef, float amplitude, float frequency, float duration, InputDevice inputDevice = null) { }

	public static void SendHapticImpulse(InputAction action, float amplitude, float duration, InputDevice inputDevice = null) { }

	public static void SendHapticImpulse(InputAction action, float amplitude, float frequency, float duration, InputDevice inputDevice = null) { }

	public static void SendHapticImpulse(InputDevice device, float amplitude, float frequency, float duration) { }

	private static void SetDpadBindingCustomValues() { }

	public static void StopHapticImpulse(InputDevice device) { }

	public static void StopHaptics(InputActionReference actionRef, InputDevice inputDevice = null) { }

	public static void StopHaptics(InputAction inputAction, InputDevice inputDevice = null) { }

	public static bool TryGetInputSourceName(InputAction inputAction, int index, out string name, InputSourceNameFlags flags = null, InputDevice inputDevice = null) { }

	public static bool TrySetControllerLateLatchAction(InputAction inputAction) { }

	public static bool TrySetControllerLateLatchAction(InputDevice device, InputFeatureUsage usage) { }

	public static bool TrySetControllerLateLatchAction(InputDevice device, string usageName) { }

	private static string UserPathToDeviceName(string userPath) { }

	private static bool ValidateActionMapConfig(OpenXRInteractionFeature interactionFeature, ActionMapConfig actionMapConfig) { }

}

