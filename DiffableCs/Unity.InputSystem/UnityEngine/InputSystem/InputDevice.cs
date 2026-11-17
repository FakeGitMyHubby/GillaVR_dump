namespace UnityEngine.InputSystem;

public class InputDevice : InputControl
{
	public enum CachingPolicy : int
	{
		CacheResult = null,
		EvaluateOnEveryRead = null,
	}

	[Flags]
	internal enum DeviceFlags : int
	{
		UpdateBeforeRender = null,
		HasStateCallbacks = null,
		HasControlsWithDefaultState = null,
		HasDontResetControls = null,
		HasEventMerger = null,
		HasEventPreProcessor = null,
		Remote = null,
		Native = null,
		DisabledInFrontend = null,
		DisabledInRuntime = null,
		DisabledWhileInBackground = null,
		DisabledStateHasBeenQueriedFromRuntime = null,
		CanRunInBackground = null,
		CanRunInBackgroundHasBeenQueried = null,
	}

	public const int InvalidDeviceId = null; //Field offset: 0x0
	internal const int kControlIndexBits = null; //Field offset: 0x0
	internal const int kStateOffsetBits = null; //Field offset: 0x0
	internal const int kStateSizeBits = null; //Field offset: 0x0
	internal const int kInvalidDeviceIndex = null; //Field offset: 0x0
	internal const int kLocalParticipantId = null; //Field offset: 0x0
	internal DeviceFlags m_DeviceFlags; //Field offset: 0xDC
	internal int m_DeviceId; //Field offset: 0xE0
	internal int m_ParticipantId; //Field offset: 0xE4
	internal int m_DeviceIndex; //Field offset: 0xE8
	internal uint m_CurrentProcessedEventBytesOnUpdate; //Field offset: 0xEC
	internal InputDeviceDescription m_Description; //Field offset: 0xF0
	internal double m_LastUpdateTimeInternal; //Field offset: 0x128
	internal uint m_CurrentUpdateStepCount; //Field offset: 0x130
	internal InternedString[] m_AliasesForEachControl; //Field offset: 0x138
	internal InternedString[] m_UsagesForEachControl; //Field offset: 0x140
	internal InputControl[] m_UsageToControl; //Field offset: 0x148
	internal InputControl[] m_ChildrenForEachControl; //Field offset: 0x150
	internal HashSet<int> m_UpdatedButtons; //Field offset: 0x158
	internal List<ButtonControl> m_ButtonControlsCheckingPressState; //Field offset: 0x160
	internal bool m_UseCachePathForButtonPresses; //Field offset: 0x168
	internal uint[] m_StateOffsetToControlMap; //Field offset: 0x170
	internal ControlBitRangeNode[] m_ControlTreeNodes; //Field offset: 0x178
	internal ushort[] m_ControlTreeIndices; //Field offset: 0x180

	public bool added
	{
		 get { } //Length: 16
	}

	[Obsolete("Use 'InputSystem.devices' instead. (UnityUpgradable) -> InputSystem.devices", False)]
	public static ReadOnlyArray<InputDevice> all
	{
		 get { } //Length: 76
	}

	public ReadOnlyArray<InputControl> allControls
	{
		 get { } //Length: 96
	}

	internal bool canDeviceRunInBackground
	{
		 get { } //Length: 184
	}

	public bool canRunInBackground
	{
		 get { } //Length: 4
	}

	public InputDeviceDescription description
	{
		 get { } //Length: 28
	}

	public int deviceId
	{
		 get { } //Length: 8
	}

	internal bool disabledInFrontend
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool disabledInRuntime
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool disabledWhileInBackground
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool enabled
	{
		 get { } //Length: 28
	}

	internal bool hasControlsWithDefaultState
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasDontResetControls
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasEventMerger
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasEventPreProcessor
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasStateCallbacks
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public double lastUpdateTime
	{
		 get { } //Length: 84
	}

	public bool native
	{
		 get { } //Length: 12
	}

	public bool remote
	{
		 get { } //Length: 12
	}

	public bool updateBeforeRender
	{
		 get { } //Length: 12
	}

	public override int valueSizeInBytes
	{
		 get { } //Length: 88
	}

	public override Type valueType
	{
		 get { } //Length: 96
	}

	public bool wasUpdatedThisFrame
	{
		 get { } //Length: 88
	}

	public InputDevice() { }

	internal void AddDeviceUsage(InternedString usage) { }

	internal static TDevice Build(string layoutName = null, string layoutVariants = null, InputDeviceDescription deviceDescription = null, bool noPrecompiledLayouts = null) { }

	internal void ClearDeviceUsages() { }

	public override bool CompareValue(void* firstStatePtr, void* secondStatePtr) { }

	internal static void DecodeStateOffsetToControlMapEntry(uint entry, out uint controlIndex, out uint stateOffset, out uint stateSize) { }

	private void DumpControlBitRangeNode(int nodeIndex, ControlBitRangeNode node, uint startOffset, uint sizeInBits, List<string> output) { }

	private void DumpControlTree(ControlBitRangeNode parentNode, uint startOffset, List<string> output) { }

	internal string DumpControlTree() { }

	internal static uint EncodeStateOffsetToControlMapEntry(uint controlIndex, uint stateOffsetInBits, uint stateSizeInBits) { }

	protected virtual long ExecuteCommand(InputDeviceCommand* commandPtr) { }

	public long ExecuteCommand(ref TCommand command) { }

	internal bool ExecuteDisableCommand() { }

	internal bool ExecuteEnableCommand() { }

	public bool get_added() { }

	public static ReadOnlyArray<InputDevice> get_all() { }

	public ReadOnlyArray<InputControl> get_allControls() { }

	internal bool get_canDeviceRunInBackground() { }

	public bool get_canRunInBackground() { }

	public InputDeviceDescription get_description() { }

	public int get_deviceId() { }

	internal bool get_disabledInFrontend() { }

	internal bool get_disabledInRuntime() { }

	internal bool get_disabledWhileInBackground() { }

	public bool get_enabled() { }

	internal bool get_hasControlsWithDefaultState() { }

	internal bool get_hasDontResetControls() { }

	internal bool get_hasEventMerger() { }

	internal bool get_hasEventPreProcessor() { }

	internal bool get_hasStateCallbacks() { }

	public double get_lastUpdateTime() { }

	public bool get_native() { }

	public bool get_remote() { }

	public bool get_updateBeforeRender() { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	public bool get_wasUpdatedThisFrame() { }

	private static bool HasDataChangedInRange(byte* deviceStatePtr, void* statePtr, uint startOffset, uint sizeInBits) { }

	public virtual void MakeCurrent() { }

	internal void NotifyAdded() { }

	internal void NotifyConfigurationChanged() { }

	internal void NotifyRemoved() { }

	protected virtual void OnAdded() { }

	protected virtual void OnConfigurationChanged() { }

	protected virtual void OnRemoved() { }

	internal bool QueryEnabledStateFromRuntime() { }

	public override object ReadValueFromBufferAsObject(void* buffer, int bufferSize) { }

	public override object ReadValueFromStateAsObject(void* statePtr) { }

	public override void ReadValueFromStateIntoBuffer(void* statePtr, void* bufferPtr, int bufferSize) { }

	internal void RemoveDeviceUsage(InternedString usage) { }

	internal bool RequestReset() { }

	internal bool RequestSync() { }

	internal void set_disabledInFrontend(bool value) { }

	internal void set_disabledInRuntime(bool value) { }

	internal void set_disabledWhileInBackground(bool value) { }

	internal void set_hasControlsWithDefaultState(bool value) { }

	internal void set_hasDontResetControls(bool value) { }

	internal void set_hasEventMerger(bool value) { }

	internal void set_hasEventPreProcessor(bool value) { }

	internal void set_hasStateCallbacks(bool value) { }

	internal void WriteChangedControlStates(byte* deviceStateBuffer, void* statePtr, uint stateSizeInBytes, uint stateOffsetInDevice) { }

	private void WriteChangedControlStatesInternal(void* statePtr, byte* deviceStatePtr, ControlBitRangeNode parentNode, uint startOffset) { }

	private void WritePartialChangedControlStatesInternal(uint stateSizeInBits, uint stateOffsetInDeviceInBits, ControlBitRangeNode parentNode, uint startOffset) { }

}

