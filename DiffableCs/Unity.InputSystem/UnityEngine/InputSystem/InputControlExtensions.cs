namespace UnityEngine.InputSystem;

[Extension]
public static class InputControlExtensions
{
	public struct ControlBuilder
	{
		[CompilerGenerated]
		private InputControl <control>k__BackingField; //Field offset: 0x0

		public InputControl control
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public ControlBuilder At(InputDevice device, int index) { }

		public ControlBuilder DontReset(bool value) { }

		public void Finish() { }

		[CompilerGenerated]
		[IsReadOnly]
		public InputControl get_control() { }

		public ControlBuilder IsButton(bool value) { }

		public ControlBuilder IsNoisy(bool value) { }

		public ControlBuilder IsSynthetic(bool value) { }

		[CompilerGenerated]
		internal void set_control(InputControl value) { }

		public ControlBuilder WithAliases(int startIndex, int count) { }

		public ControlBuilder WithChildren(int startIndex, int count) { }

		public ControlBuilder WithDefaultState(PrimitiveValue value) { }

		public ControlBuilder WithDisplayName(string displayName) { }

		public ControlBuilder WithLayout(InternedString layout) { }

		public ControlBuilder WithMinAndMax(PrimitiveValue min, PrimitiveValue max) { }

		public ControlBuilder WithName(string name) { }

		public ControlBuilder WithParent(InputControl parent) { }

		public ControlBuilder WithProcessor(TProcessor processor) { }

		public ControlBuilder WithShortDisplayName(string shortDisplayName) { }

		public ControlBuilder WithStateBlock(InputStateBlock stateBlock) { }

		public ControlBuilder WithUsages(int startIndex, int count) { }

	}

	[Flags]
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
		[CompilerGenerated]
		private InputDevice <device>k__BackingField; //Field offset: 0x0

		public InputDevice device
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			internal set { } //Length: 8
		}

		public void Finish() { }

		[CompilerGenerated]
		[IsReadOnly]
		public InputDevice get_device() { }

		public DeviceBuilder IsNoisy(bool value) { }

		[CompilerGenerated]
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

	[Flags]
	public enum Enumerate : int
	{
		IgnoreControlsInDefaultState = null,
		IgnoreControlsInCurrentState = null,
		IncludeSyntheticControls = null,
		IncludeNoisyControls = null,
		IncludeNonLeafControls = null,
	}

	public struct InputEventControlCollection : TResult, T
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

	public struct InputEventControlEnumerator : T11, T, T11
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


	[Extension]
	internal static void AccumulateValueInEvent(InputControl<Vector2> control, void* currentStatePtr, InputEventPtr newState) { }

	[Extension]
	public static void AccumulateValueInEvent(InputControl<float> control, void* currentStatePtr, InputEventPtr newState) { }

	[Extension]
	internal static string BuildPath(InputControl control, string deviceLayout, StringBuilder builder = null) { }

	[Extension]
	public static bool CheckStateIsAtDefault(InputControl control, void* statePtr, void* maskPtr = null) { }

	[Extension]
	public static bool CheckStateIsAtDefault(InputControl control) { }

	[Extension]
	public static bool CheckStateIsAtDefaultIgnoringNoise(InputControl control, void* statePtr) { }

	[Extension]
	public static bool CheckStateIsAtDefaultIgnoringNoise(InputControl control) { }

	[Extension]
	public static bool CompareState(InputControl control, void* statePtr, void* maskPtr = null) { }

	[Extension]
	public static bool CompareState(InputControl control, void* firstStatePtr, void* secondStatePtr, void* maskPtr = null) { }

	[Extension]
	public static bool CompareStateIgnoringNoise(InputControl control, void* statePtr) { }

	[Extension]
	public static void CopyState(InputDevice device, out TState state) { }

	[Extension]
	public static void CopyState(InputDevice device, void* buffer, int bufferSizeInBytes) { }

	[Extension]
	public static InputEventControlCollection EnumerateChangedControls(InputEventPtr eventPtr, InputDevice device = null, float magnitudeThreshold = null) { }

	[Extension]
	public static InputEventControlCollection EnumerateControls(InputEventPtr eventPtr, Enumerate flags, InputDevice device = null, float magnitudeThreshold = null) { }

	[Extension]
	public static void FindControlsRecursive(InputControl parent, IList<TControl> controls, Func<TControl, bool> predicate) { }

	[Extension]
	public static TControl FindInParentChain(InputControl control) { }

	[Extension]
	[IteratorStateMachine(typeof(<GetAllButtonPresses>d__43))]
	public static IEnumerable<InputControl> GetAllButtonPresses(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	[Extension]
	public static InputControl GetFirstButtonPressOrNull(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	[Extension]
	public static void* GetStatePtrFromStateEvent(InputControl control, InputEventPtr eventPtr) { }

	[Extension]
	internal static void* GetStatePtrFromStateEventUnchecked(InputControl control, InputEventPtr eventPtr, FourCC eventType) { }

	[Extension]
	public static bool HasButtonPress(InputEventPtr eventPtr, float magnitude = null, bool buttonControlsOnly = null) { }

	[Extension]
	public static bool HasValueChangeInEvent(InputControl control, InputEventPtr eventPtr) { }

	[Extension]
	public static bool HasValueChangeInState(InputControl control, void* statePtr) { }

	[Extension]
	public static bool IsActuated(InputControl control, float threshold = null) { }

	[Extension]
	public static bool IsPressed(InputControl control, float buttonPressPoint = null) { }

	[Extension]
	public static void QueueValueChange(InputControl<TValue> control, TValue value, double time = null) { }

	[Extension]
	public static object ReadDefaultValueAsObject(InputControl control) { }

	[Extension]
	public static TValue ReadUnprocessedValueFromEvent(InputControl<TValue> control, InputEventPtr eventPtr) { }

	[Extension]
	public static bool ReadUnprocessedValueFromEvent(InputControl<TValue> control, InputEventPtr inputEvent, out TValue value) { }

	[Extension]
	public static object ReadValueAsObject(InputControl control) { }

	[Extension]
	public static bool ReadValueFromEvent(InputControl<TValue> control, InputEventPtr inputEvent, out TValue value) { }

	[Extension]
	public static TValue ReadValueFromEvent(InputControl<TValue> control, InputEventPtr inputEvent) { }

	[Extension]
	public static object ReadValueFromEventAsObject(InputControl control, InputEventPtr inputEvent) { }

	[Extension]
	public static void ReadValueIntoBuffer(InputControl control, void* buffer, int bufferSize) { }

	[Extension]
	public static bool ResetToDefaultStateInEvent(InputControl control, InputEventPtr eventPtr) { }

	[Extension]
	public static DeviceBuilder Setup(InputDevice device, int controlCount, int usageCount, int aliasCount) { }

	[Extension]
	public static ControlBuilder Setup(InputControl control) { }

	[Extension]
	public static void WriteValueFromObjectIntoEvent(InputControl control, InputEventPtr eventPtr, object value) { }

	[Extension]
	public static void WriteValueIntoEvent(InputControl<TValue> control, TValue value, InputEventPtr eventPtr) { }

	[Extension]
	public static void WriteValueIntoEvent(InputControl control, TValue value, InputEventPtr eventPtr) { }

	[Extension]
	public static void WriteValueIntoState(InputControl control, void* statePtr) { }

	[Extension]
	public static void WriteValueIntoState(InputControl control, TValue value, void* statePtr) { }

	[Extension]
	public static void WriteValueIntoState(InputControl<TValue> control, TValue value, void* statePtr) { }

	[Extension]
	public static void WriteValueIntoState(InputControl<TValue> control, void* statePtr) { }

	[Extension]
	public static void WriteValueIntoState(InputControl<TValue> control, TValue value, ref TState state) { }

}

