namespace UnityEngine.InputSystem;

public static class InputControlExtensions
{
	public struct ControlBuilder
	{
		private InputControl <control>k__BackingField; //Field offset: 0x0

		public InputControl control
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public ControlBuilder At(InputDevice device, int index) { }

		public ControlBuilder DontReset(bool value) { }

		public void Finish() { }

		public InputControl get_control() { }

		public ControlBuilder IsButton(bool value) { }

		public ControlBuilder IsNoisy(bool value) { }

		public ControlBuilder IsSynthetic(bool value) { }

		internal void set_control(InputControl value) { }

		public ControlBuilder WithAliases(int startIndex, int count) { }

		public ControlBuilder WithChildren(int startIndex, int count) { }

		public ControlBuilder WithDefaultState(PrimitiveValue value) { }

		public ControlBuilder WithDisplayName(string displayName) { }

		public ControlBuilder WithLayout(InternedString layout) { }

		public ControlBuilder WithMinAndMax(PrimitiveValue min, PrimitiveValue max) { }

		public ControlBuilder WithName(string name) { }

		public ControlBuilder WithParent(InputControl parent) { }

		public ControlBuilder WithProcessor(TValue processor) { }

		public ControlBuilder WithShortDisplayName(string shortDisplayName) { }

		public ControlBuilder WithStateBlock(InputStateBlock stateBlock) { }

		public ControlBuilder WithUsages(int startIndex, int count) { }

	}

	internal enum ControlFlags : int
	{
		ConfigUpToDate = null,
		IsNoisy = null,
		IsSynthetic = null,
		IsButton = null,
		DontReset = null,
		SetupFinished = null,
		UsesStateFromOtherControl = null,
	}

	public struct DeviceBuilder
	{
		private InputDevice <device>k__BackingField; //Field offset: 0x0

		public InputDevice device
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public void Finish() { }

		public InputDevice get_device() { }

		public DeviceBuilder IsNoisy(bool value) { }

		internal void set_device(InputDevice value) { }

		public DeviceBuilder WithChildren(int startIndex, int count) { }

		public DeviceBuilder WithControlAlias(int controlIndex, InternedString alias) { }

		public DeviceBuilder WithControlTree(byte[] controlTreeNodes, ushort[] controlTreeIndicies) { }

		public DeviceBuilder WithControlUsage(int controlIndex, InternedString usage, InputControl control) { }

		public DeviceBuilder WithDisplayName(string displayName) { }

		public DeviceBuilder WithLayout(InternedString layout) { }

		public DeviceBuilder WithName(string name) { }

		public DeviceBuilder WithShortDisplayName(string shortDisplayName) { }

		public DeviceBuilder WithStateBlock(InputStateBlock stateBlock) { }

		public DeviceBuilder WithStateOffsetToControlIndexMap(uint[] map) { }

	}

	public enum Enumerate : int
	{
		IgnoreControlsInDefaultState = null,
		IgnoreControlsInCurrentState = null,
		IncludeSyntheticControls = null,
		IncludeNoisyControls = null,
		IncludeNonLeafControls = null,
	}

	public struct InputEventControlCollection : T, IEquatable<NetworkId>
	{
		internal InputDevice m_Device; //Field offset: 0x0
		internal InputEventPtr m_EventPtr; //Field offset: 0x8
		internal Enumerate m_Flags; //Field offset: 0x10
		internal float m_MagnitudeThreshold; //Field offset: 0x14

		public InputEventPtr eventPtr
		{
			 get { } //Length: 8
		}

		public InputEventPtr get_eventPtr() { }

		public InputEventControlEnumerator GetEnumerator() { }

		private IEnumerator<InputControl> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputControl>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public struct InputEventControlEnumerator : T, IEquatable<NetworkObjectNestingKey>, T
	{
		private Enumerate m_Flags; //Field offset: 0x0
		private readonly InputDevice m_Device; //Field offset: 0x8
		private readonly uint[] m_StateOffsetToControlIndex; //Field offset: 0x10
		private readonly int m_StateOffsetToControlIndexLength; //Field offset: 0x18
		private readonly InputControl[] m_AllControls; //Field offset: 0x20
		private byte* m_DefaultState; //Field offset: 0x28
		private byte* m_CurrentState; //Field offset: 0x30
		private byte* m_NoiseMask; //Field offset: 0x38
		private InputEventPtr m_EventPtr; //Field offset: 0x40
		private InputControl m_CurrentControl; //Field offset: 0x48
		private int m_CurrentIndexInStateOffsetToControlIndexMap; //Field offset: 0x50
		private uint m_CurrentControlStateBitOffset; //Field offset: 0x54
		private byte* m_EventState; //Field offset: 0x58
		private uint m_CurrentBitOffset; //Field offset: 0x60
		private uint m_EndBitOffset; //Field offset: 0x64
		private float m_MagnitudeThreshold; //Field offset: 0x68

		public InputControl Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		internal InputEventControlEnumerator(InputEventPtr eventPtr, InputDevice device, Enumerate flags, float magnitudeThreshold = null) { }

		private bool CheckCurrent(uint numBits) { }

		private bool CheckDefault(uint numBits) { }

		public void Dispose() { }

		public InputControl get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}


	internal static void AccumulateValueInEvent(InputControl<Vector2> control, void* currentStatePtr, InputEventPtr newState) { }

	public static void AccumulateValueInEvent(InputControl<float> control, void* currentStatePtr, InputEventPtr newState) { }

	internal static string BuildPath(InputControl control, string deviceLayout, StringBuilder builder = null) { }

	public static bool CheckStateIsAtDefault(InputControl control, void* statePtr, void* maskPtr = null) { }

	public static bool CheckStateIsAtDefault(InputControl control) { }

	public static bool CheckStateIsAtDefaultIgnoringNoise(InputControl control, void* statePtr) { }

	public static bool CheckStateIsAtDefaultIgnoringNoise(InputControl control) { }

	public static bool CompareState(InputControl control, void* statePtr, void* maskPtr = null) { }

	public static bool CompareState(InputControl control, void* firstStatePtr, void* secondStatePtr, void* maskPtr = null) { }

	public static bool CompareStateIgnoringNoise(InputControl control, void* statePtr) { }

	public static void CopyState(InputDevice device, out TValue state) { }

	public static void CopyState(InputDevice device, void* buffer, int bufferSizeInBytes) { }

	public static InputEventControlCollection EnumerateChangedControls(InputEventPtr eventPtr, InputDevice device = null, float magnitudeThreshold = null) { }

	public static InputEventControlCollection EnumerateControls(InputEventPtr eventPtr, Enumerate flags, InputDevice device = null, float magnitudeThreshold = null) { }

	public static void FindControlsRecursive(InputControl parent, IList<TState> controls, Func<TState, bool> predicate) { }

	public static TProcessor FindInParentChain(InputControl control) { }

	public static IEnumerable<InputControl> GetAllButtonPresses(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	public static InputControl GetFirstButtonPressOrNull(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	public static void* GetStatePtrFromStateEvent(InputControl control, InputEventPtr eventPtr) { }

	internal static void* GetStatePtrFromStateEventUnchecked(InputControl control, InputEventPtr eventPtr, FourCC eventType) { }

	public static bool HasButtonPress(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	public static bool HasValueChangeInEvent(InputControl control, InputEventPtr eventPtr) { }

	public static bool HasValueChangeInState(InputControl control, void* statePtr) { }

	public static bool IsActuated(InputControl control, float threshold = null) { }

	public static bool IsPressed(InputControl control, float buttonPressPoint = null) { }

	public static void QueueValueChange(InputControl<TValue> control, TValue value, double time = null) { }

	public static object ReadDefaultValueAsObject(InputControl control) { }

	public static TValue ReadUnprocessedValueFromEvent(InputControl<TValue> control, InputEventPtr eventPtr) { }

	public static bool ReadUnprocessedValueFromEvent(InputControl<TValue> control, InputEventPtr inputEvent, out TValue value) { }

	public static object ReadValueAsObject(InputControl control) { }

	public static bool ReadValueFromEvent(InputControl<TControl> control, InputEventPtr inputEvent, out TControl value) { }

	public static TValue ReadValueFromEvent(InputControl<TValue> control, InputEventPtr inputEvent) { }

	public static object ReadValueFromEventAsObject(InputControl control, InputEventPtr inputEvent) { }

	public static void ReadValueIntoBuffer(InputControl control, void* buffer, int bufferSize) { }

	public static bool ResetToDefaultStateInEvent(InputControl control, InputEventPtr eventPtr) { }

	public static DeviceBuilder Setup(InputDevice device, int controlCount, int usageCount, int aliasCount) { }

	public static ControlBuilder Setup(InputControl control) { }

	public static void WriteValueFromObjectIntoEvent(InputControl control, InputEventPtr eventPtr, object value) { }

	public static void WriteValueIntoEvent(InputControl<TState> control, TState value, InputEventPtr eventPtr) { }

	public static void WriteValueIntoEvent(InputControl control, TValue value, InputEventPtr eventPtr) { }

	public static void WriteValueIntoState(InputControl control, void* statePtr) { }

	public static void WriteValueIntoState(InputControl control, TValue value, void* statePtr) { }

	public static void WriteValueIntoState(InputControl<TValue> control, TValue value, void* statePtr) { }

	public static void WriteValueIntoState(InputControl<TValue> control, void* statePtr) { }

	public static void WriteValueIntoState(InputControl<TValue> control, TValue value, ref TValue state) { }

}

