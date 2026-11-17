namespace UnityEngine.InputSystem;

[DebuggerDisplay("{DebuggerDisplay(),nq}")]
[DefaultMember("Item")]
public abstract class InputControl
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InputEventPtr, InputControl> <>9__80_0; //Field offset: 0x8
		public static Func<InputControl, bool> <>9__80_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal InputControl <get_onAnyButtonPress>b__80_0(InputEventPtr e) { }

		internal bool <get_onAnyButtonPress>b__80_1(InputControl c) { }

	}

	protected internal InputStateBlock m_StateBlock; //Field offset: 0x10
	internal InternedString m_Name; //Field offset: 0x20
	internal string m_Path; //Field offset: 0x30
	internal string m_DisplayName; //Field offset: 0x38
	internal string m_DisplayNameFromLayout; //Field offset: 0x40
	internal string m_ShortDisplayName; //Field offset: 0x48
	internal string m_ShortDisplayNameFromLayout; //Field offset: 0x50
	internal InternedString m_Layout; //Field offset: 0x58
	internal InternedString m_Variants; //Field offset: 0x68
	internal InputDevice m_Device; //Field offset: 0x78
	internal InputControl m_Parent; //Field offset: 0x80
	internal int m_UsageCount; //Field offset: 0x88
	internal int m_UsageStartIndex; //Field offset: 0x8C
	internal int m_AliasCount; //Field offset: 0x90
	internal int m_AliasStartIndex; //Field offset: 0x94
	internal int m_ChildCount; //Field offset: 0x98
	internal int m_ChildStartIndex; //Field offset: 0x9C
	internal ControlFlags m_ControlFlags; //Field offset: 0xA0
	internal bool m_CachedValueIsStale; //Field offset: 0xA4
	internal bool m_UnprocessedCachedValueIsStale; //Field offset: 0xA5
	internal PrimitiveValue m_DefaultState; //Field offset: 0xA8
	internal PrimitiveValue m_MinValue; //Field offset: 0xB8
	internal PrimitiveValue m_MaxValue; //Field offset: 0xC8
	internal FourCC m_OptimizedControlDataType; //Field offset: 0xD8

	public ReadOnlyArray<InternedString> aliases
	{
		 get { } //Length: 112
	}

	public ReadOnlyArray<InputControl> children
	{
		 get { } //Length: 112
	}

	protected internal void* currentStatePtr
	{
		 get { } //Length: 20
	}

	protected internal void* defaultStatePtr
	{
		 get { } //Length: 72
	}

	public InputDevice device
	{
		 get { } //Length: 8
	}

	public string displayName
	{
		 get { } //Length: 88
		protected set { } //Length: 8
	}

	internal bool dontReset
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasDefaultState
	{
		 get { } //Length: 32
	}

	internal bool isButton
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isConfigUpToDate
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	internal bool isSetupFinished
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public InputControl Item
	{
		 get { } //Length: 128
	}

	public string layout
	{
		 get { } //Length: 16
	}

	public float magnitude
	{
		 get { } //Length: 4
	}

	public string name
	{
		 get { } //Length: 16
	}

	protected internal void* noiseMaskPtr
	{
		 get { } //Length: 72
	}

	public bool noisy
	{
		 get { } //Length: 12
		internal set { } //Length: 216
	}

	public FourCC optimizedControlDataType
	{
		 get { } //Length: 8
	}

	public InputControl parent
	{
		 get { } //Length: 8
	}

	public string path
	{
		 get { } //Length: 84
	}

	protected internal void* previousFrameStatePtr
	{
		 get { } //Length: 20
	}

	public string shortDisplayName
	{
		 get { } //Length: 68
		protected set { } //Length: 8
	}

	public InputStateBlock stateBlock
	{
		 get { } //Length: 12
	}

	protected internal uint stateOffsetRelativeToDeviceRoot
	{
		 get { } //Length: 104
	}

	public bool synthetic
	{
		 get { } //Length: 12
		internal set { } //Length: 32
	}

	public ReadOnlyArray<InternedString> usages
	{
		 get { } //Length: 112
	}

	internal bool usesStateFromOtherControl
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public abstract int valueSizeInBytes
	{
		 get { } //Length: 0
	}

	public abstract Type valueType
	{
		 get { } //Length: 0
	}

	public string variants
	{
		 get { } //Length: 16
	}

	protected InputControl() { }

	internal virtual void AddProcessor(object first) { }

	public void ApplyParameterChanges() { }

	internal void BakeOffsetIntoStateBlockRecursive(uint offset) { }

	protected virtual FourCC CalculateOptimizedControlDataType() { }

	internal void CallFinishSetupRecursive() { }

	public abstract bool CompareValue(void* firstStatePtr, void* secondStatePtr) { }

	private string DebuggerDisplay() { }

	[Conditional("UNITY_EDITOR")]
	internal void EnsureOptimizationTypeHasNotChanged() { }

	public virtual float EvaluateMagnitude(void* statePtr) { }

	public float EvaluateMagnitude() { }

	protected virtual void FinishSetup() { }

	public ReadOnlyArray<InternedString> get_aliases() { }

	public ReadOnlyArray<InputControl> get_children() { }

	protected internal void* get_currentStatePtr() { }

	protected internal void* get_defaultStatePtr() { }

	public InputDevice get_device() { }

	public string get_displayName() { }

	internal bool get_dontReset() { }

	internal bool get_hasDefaultState() { }

	internal bool get_isButton() { }

	internal bool get_isConfigUpToDate() { }

	internal bool get_isSetupFinished() { }

	public InputControl get_Item(string path) { }

	public string get_layout() { }

	public float get_magnitude() { }

	public string get_name() { }

	protected internal void* get_noiseMaskPtr() { }

	public bool get_noisy() { }

	public FourCC get_optimizedControlDataType() { }

	public InputControl get_parent() { }

	public string get_path() { }

	protected internal void* get_previousFrameStatePtr() { }

	public string get_shortDisplayName() { }

	public InputStateBlock get_stateBlock() { }

	protected internal uint get_stateOffsetRelativeToDeviceRoot() { }

	public bool get_synthetic() { }

	public ReadOnlyArray<InternedString> get_usages() { }

	internal bool get_usesStateFromOtherControl() { }

	public abstract int get_valueSizeInBytes() { }

	public abstract Type get_valueType() { }

	public string get_variants() { }

	public InputControl GetChildControl(string path) { }

	public TControl GetChildControl(string path) { }

	internal int GetDeviceIndex() { }

	internal bool IsValueConsideredPressed(float value) { }

	internal string MakeChildPath(string path) { }

	internal void MarkAsStale() { }

	internal void MarkAsStaleRecursively() { }

	public abstract object ReadValueFromBufferAsObject(void* buffer, int bufferSize) { }

	public abstract object ReadValueFromStateAsObject(void* statePtr) { }

	public abstract void ReadValueFromStateIntoBuffer(void* statePtr, void* bufferPtr, int bufferSize) { }

	protected virtual void RefreshConfiguration() { }

	protected void RefreshConfigurationIfNeeded() { }

	protected void set_displayName(string value) { }

	internal void set_dontReset(bool value) { }

	internal void set_isButton(bool value) { }

	internal void set_isConfigUpToDate(bool value) { }

	internal void set_isSetupFinished(bool value) { }

	internal void set_noisy(bool value) { }

	protected void set_shortDisplayName(string value) { }

	internal void set_synthetic(bool value) { }

	internal void set_usesStateFromOtherControl(bool value) { }

	private void SetOptimizedControlDataType() { }

	internal void SetOptimizedControlDataTypeRecursively() { }

	public override string ToString() { }

	public InputControl TryGetChildControl(string path) { }

	public TControl TryGetChildControl(string path) { }

	public virtual void WriteValueFromBufferIntoState(void* bufferPtr, int bufferSize, void* statePtr) { }

	public virtual void WriteValueFromObjectIntoState(object value, void* statePtr) { }

}

