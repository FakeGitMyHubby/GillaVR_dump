namespace UnityEngine.InputSystem;

[DefaultMember("Item")]
public sealed class InputActionMap : TRet, T, T9, T, T9, T, T9
{
	[CompilerGenerated]
	private sealed class <get_bindings>d__9 : T, T9, T, T9, T
	{
		private int <>1__state; //Field offset: 0x10
		private InputBinding <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x70
		public InputActionAsset <>4__this; //Field offset: 0x78
		private int <numActionMaps>5__2; //Field offset: 0x80
		private int <i>5__3; //Field offset: 0x84
		private InputBinding[] <bindings>5__4; //Field offset: 0x88
		private int <numBindings>5__5; //Field offset: 0x90
		private int <n>5__6; //Field offset: 0x94

		private InputBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBinding>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 16
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 100
		}

		[DebuggerHidden]
		public <get_bindings>d__9(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<InputBinding> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputBinding>.GetEnumerator() { }

		[DebuggerHidden]
		private InputBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBinding>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal struct BindingJson
	{
		public string name; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public string path; //Field offset: 0x10
		public string interactions; //Field offset: 0x18
		public string processors; //Field offset: 0x20
		public string groups; //Field offset: 0x28
		public string action; //Field offset: 0x30
		public bool isComposite; //Field offset: 0x38
		public bool isPartOfComposite; //Field offset: 0x39

		public static BindingJson FromBinding(ref InputBinding binding) { }

		public InputBinding ToBinding() { }

	}

	internal struct BindingOverrideJson
	{
		public string action; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public string path; //Field offset: 0x10
		public string interactions; //Field offset: 0x18
		public string processors; //Field offset: 0x20

		public static BindingOverrideJson FromBinding(InputBinding binding, string actionName) { }

		public static BindingOverrideJson FromBinding(InputBinding binding) { }

		public static InputBinding ToBinding(BindingOverrideJson bindingOverride) { }

	}

	internal struct BindingOverrideListJson
	{
		public List<BindingOverrideJson> bindings; //Field offset: 0x0

	}

	internal struct DeviceArray
	{
		private bool m_HaveValue; //Field offset: 0x0
		private int m_DeviceCount; //Field offset: 0x4
		private InputDevice[] m_DeviceArray; //Field offset: 0x8

		public Nullable<ReadOnlyArray<InputDevice>> Get() { }

		public int IndexOf(InputDevice device) { }

		public bool Remove(InputDevice device) { }

		public bool Set(Nullable<ReadOnlyArray<InputDevice>> devices) { }

	}

	[Flags]
	private enum Flags : int
	{
		NeedToResolveBindings = null,
		BindingResolutionNeedsFullReResolve = null,
		ControlsForEachActionInitialized = null,
		BindingsForEachActionInitialized = null,
	}

	internal struct ReadActionJson
	{
		public string name; //Field offset: 0x0
		public string type; //Field offset: 0x8
		public string id; //Field offset: 0x10
		public string expectedControlType; //Field offset: 0x18
		public string expectedControlLayout; //Field offset: 0x20
		public string processors; //Field offset: 0x28
		public string interactions; //Field offset: 0x30
		public bool passThrough; //Field offset: 0x38
		public bool initialStateCheck; //Field offset: 0x39
		public BindingJson[] bindings; //Field offset: 0x40

		public InputAction ToAction(string actionName = null) { }

	}

	internal struct ReadMapJson
	{
		public string name; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public ReadActionJson[] actions; //Field offset: 0x10
		public BindingJson[] bindings; //Field offset: 0x18

	}

	internal struct WriteActionJson
	{
		public string name; //Field offset: 0x0
		public string type; //Field offset: 0x8
		public string id; //Field offset: 0x10
		public string expectedControlType; //Field offset: 0x18
		public string processors; //Field offset: 0x20
		public string interactions; //Field offset: 0x28
		public bool initialStateCheck; //Field offset: 0x30

		public static WriteActionJson FromAction(InputAction action) { }

	}

	internal struct WriteFileJson
	{
		public WriteMapJson[] maps; //Field offset: 0x0

		public static WriteFileJson FromMap(InputActionMap map) { }

		public static WriteFileJson FromMaps(IEnumerable<InputActionMap> maps) { }

	}

	internal struct WriteMapJson
	{
		public string name; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public WriteActionJson[] actions; //Field offset: 0x10
		public BindingJson[] bindings; //Field offset: 0x18

		public static WriteMapJson FromMap(InputActionMap map) { }

	}

	private static readonly ProfilerMarker k_ResolveBindingsProfilerMarker; //Field offset: 0x0
	internal static int s_DeferBindingResolution; //Field offset: 0x8
	internal static bool s_NeedToResolveBindings; //Field offset: 0xC
	[SerializeField]
	internal string m_Name; //Field offset: 0x10
	[SerializeField]
	internal string m_Id; //Field offset: 0x18
	[SerializeField]
	internal InputActionAsset m_Asset; //Field offset: 0x20
	[SerializeField]
	internal InputAction[] m_Actions; //Field offset: 0x28
	[SerializeField]
	internal InputBinding[] m_Bindings; //Field offset: 0x30
	private InputBinding[] m_BindingsForEachAction; //Field offset: 0x38
	private InputControl[] m_ControlsForEachAction; //Field offset: 0x40
	internal int m_EnabledActionsCount; //Field offset: 0x48
	internal InputAction m_SingletonAction; //Field offset: 0x50
	internal int m_MapIndexInState; //Field offset: 0x58
	internal InputActionState m_State; //Field offset: 0x60
	internal Nullable<InputBinding> m_BindingMask; //Field offset: 0x68
	private Flags m_Flags; //Field offset: 0xC8
	internal int m_ParameterOverridesCount; //Field offset: 0xCC
	internal ParameterOverride[] m_ParameterOverrides; //Field offset: 0xD0
	internal DeviceArray m_Devices; //Field offset: 0xD8
	internal CallbackArray<Action<CallbackContext>> m_ActionCallbacks; //Field offset: 0xE8
	internal Dictionary<string, int> m_ActionIndexByNameOrId; //Field offset: 0x138

	public event Action<CallbackContext> actionTriggered
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	public ReadOnlyArray<InputAction> actions
	{
		 get { } //Length: 96
	}

	public InputActionAsset asset
	{
		 get { } //Length: 8
	}

	public Nullable<InputBinding> bindingMask
	{
		 get { } //Length: 16
		 set { } //Length: 308
	}

	private bool bindingResolutionNeedsFullReResolve
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public ReadOnlyArray<InputBinding> bindings
	{
		 get { } //Length: 96
	}

	private bool bindingsForEachActionInitialized
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		 get { } //Length: 132
	}

	private bool controlsForEachActionInitialized
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public Nullable<ReadOnlyArray<InputDevice>> devices
	{
		 get { } //Length: 212
		 set { } //Length: 68
	}

	public bool enabled
	{
		 get { } //Length: 16
	}

	public Guid id
	{
		 get { } //Length: 72
	}

	internal Guid idDontGenerate
	{
		 get { } //Length: 72
	}

	public InputAction Item
	{
		 get { } //Length: 220
	}

	public string name
	{
		 get { } //Length: 8
	}

	private bool needToResolveBindings
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	private IEnumerable<InputBinding> UnityEngine.InputSystem.IInputActionCollection2.bindings
	{
		 get { } //Length: 100
	}

	private static InputActionMap() { }

	public InputActionMap(string name) { }

	public InputActionMap() { }

	public void add_actionTriggered(Action<CallbackContext> value) { }

	internal void ClearActionLookupTable() { }

	internal void ClearCachedActionData(bool onlyControls = null) { }

	public InputActionMap Clone() { }

	public bool Contains(InputAction action) { }

	public void Disable() { }

	public void Dispose() { }

	public void Enable() { }

	public InputAction FindAction(Guid id) { }

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = null) { }

	internal int FindActionIndex(string nameOrId) { }

	private int FindActionIndex(Guid id) { }

	public int FindBinding(InputBinding mask, out InputAction action) { }

	internal int FindBindingRelativeToMap(InputBinding mask) { }

	public static InputActionMap[] FromJson(string json) { }

	internal void GenerateId() { }

	public ReadOnlyArray<InputAction> get_actions() { }

	public InputActionAsset get_asset() { }

	public Nullable<InputBinding> get_bindingMask() { }

	private bool get_bindingResolutionNeedsFullReResolve() { }

	public ReadOnlyArray<InputBinding> get_bindings() { }

	private bool get_bindingsForEachActionInitialized() { }

	public ReadOnlyArray<InputControlScheme> get_controlSchemes() { }

	private bool get_controlsForEachActionInitialized() { }

	public Nullable<ReadOnlyArray<InputDevice>> get_devices() { }

	public bool get_enabled() { }

	public Guid get_id() { }

	internal Guid get_idDontGenerate() { }

	public InputAction get_Item(string actionNameOrId) { }

	public string get_name() { }

	private bool get_needToResolveBindings() { }

	internal ReadOnlyArray<InputBinding> GetBindingsForSingleAction(InputAction action) { }

	internal ReadOnlyArray<InputControl> GetControlsForSingleAction(InputAction action) { }

	public IEnumerator<InputAction> GetEnumerator() { }

	public bool IsUsableWithDevice(InputDevice device) { }

	internal bool LazyResolveBindings(bool fullResolve) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	internal void OnBindingModified() { }

	internal void OnSetupChanged() { }

	internal void OnWantToChangeSetup() { }

	public void remove_actionTriggered(Action<CallbackContext> value) { }

	internal void ResolveBindings() { }

	internal bool ResolveBindingsIfNecessary() { }

	public void set_bindingMask(Nullable<InputBinding> value) { }

	private void set_bindingResolutionNeedsFullReResolve(bool value) { }

	private void set_bindingsForEachActionInitialized(bool value) { }

	private void set_controlsForEachActionInitialized(bool value) { }

	public void set_devices(Nullable<ReadOnlyArray<InputDevice>> value) { }

	private void set_needToResolveBindings(bool value) { }

	private void SetUpActionLookupTable() { }

	private void SetUpPerActionControlAndBindingArrays() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private object System.ICloneable.Clone() { }

	public static string ToJson(IEnumerable<InputActionMap> maps) { }

	public string ToJson() { }

	public override string ToString() { }

	private IEnumerable<InputBinding> UnityEngine.InputSystem.IInputActionCollection2.get_bindings() { }

}

