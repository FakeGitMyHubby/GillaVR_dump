namespace UnityEngine.InputSystem;

[DefaultMember("Item")]
public class InputActionAsset : ScriptableObject, T9, T, T9, T
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__33 : T9, T, T9
	{
		private int <>1__state; //Field offset: 0x10
		private InputAction <>2__current; //Field offset: 0x18
		public InputActionAsset <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private ReadOnlyArray<InputAction> <actions>5__3; //Field offset: 0x30
		private int <actionCount>5__4; //Field offset: 0x40
		private int <n>5__5; //Field offset: 0x44

		private InputAction System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputAction>.Current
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
		public <GetEnumerator>d__33(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private InputAction System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputAction>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public struct CallbackContext
	{
		internal InputActionState m_State; //Field offset: 0x0
		internal int m_ActionIndex; //Field offset: 0x8

		public InputAction action
		{
			 get { } //Length: 48
		}

		private int actionIndex
		{
			 get { } //Length: 8
		}

		private int bindingIndex
		{
			 get { } //Length: 52
		}

		public bool canceled
		{
			 get { } //Length: 56
		}

		public InputControl control
		{
			 get { } //Length: 68
		}

		private int controlIndex
		{
			 get { } //Length: 52
		}

		public double duration
		{
			 get { } //Length: 104
		}

		public IInputInteraction interaction
		{
			 get { } //Length: 88
		}

		private int interactionIndex
		{
			 get { } //Length: 52
		}

		public bool performed
		{
			 get { } //Length: 56
		}

		public InputActionPhase phase
		{
			 get { } //Length: 48
		}

		public bool started
		{
			 get { } //Length: 56
		}

		public double startTime
		{
			 get { } //Length: 56
		}

		public double time
		{
			 get { } //Length: 56
		}

		public int valueSizeInBytes
		{
			 get { } //Length: 80
		}

		public Type valueType
		{
			 get { } //Length: 80
		}

		public InputAction get_action() { }

		private int get_actionIndex() { }

		private int get_bindingIndex() { }

		public bool get_canceled() { }

		public InputControl get_control() { }

		private int get_controlIndex() { }

		public double get_duration() { }

		public IInputInteraction get_interaction() { }

		private int get_interactionIndex() { }

		public bool get_performed() { }

		public InputActionPhase get_phase() { }

		public bool get_started() { }

		public double get_startTime() { }

		public double get_time() { }

		public int get_valueSizeInBytes() { }

		public Type get_valueType() { }

		public void ReadValue(void* buffer, int bufferSize) { }

		public TValue ReadValue() { }

		public bool ReadValueAsButton() { }

		public object ReadValueAsObject() { }

		public override string ToString() { }

	}

	private static class JsonVersion
	{
		public const int Version0 = null; //Field offset: 0x0
		public const int Version1 = null; //Field offset: 0x0
		public const int Current = null; //Field offset: 0x0

	}

	internal struct ReadFileJson
	{
		public int version; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public ReadMapJson[] maps; //Field offset: 0x10
		public SchemeJson[] controlSchemes; //Field offset: 0x18

		public void ToAsset(InputActionAsset asset) { }

	}

	internal struct WriteFileJson
	{
		public int version; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public WriteMapJson[] maps; //Field offset: 0x10
		public SchemeJson[] controlSchemes; //Field offset: 0x18

	}

	internal struct WriteFileJsonNoName
	{
		public WriteMapJson[] maps; //Field offset: 0x0
		public SchemeJson[] controlSchemes; //Field offset: 0x8

	}

	public const string Extension = null; //Field offset: 0x0
	internal const string kDefaultAssetLayoutJson = null; //Field offset: 0x0
	[SerializeField]
	internal InputActionMap[] m_ActionMaps; //Field offset: 0x18
	[SerializeField]
	internal InputControlScheme[] m_ControlSchemes; //Field offset: 0x20
	[SerializeField]
	internal bool m_IsProjectWide; //Field offset: 0x28
	internal InputActionState m_SharedStateForAllMaps; //Field offset: 0x30
	internal Nullable<InputBinding> m_BindingMask; //Field offset: 0x38
	internal int m_ParameterOverridesCount; //Field offset: 0x98
	internal ParameterOverride[] m_ParameterOverrides; //Field offset: 0xA0
	internal DeviceArray m_Devices; //Field offset: 0xA8

	public ReadOnlyArray<InputActionMap> actionMaps
	{
		 get { } //Length: 96
	}

	public Nullable<InputBinding> bindingMask
	{
		 get { } //Length: 16
		 set { } //Length: 308
	}

	public IEnumerable<InputBinding> bindings
	{
		[IteratorStateMachine(typeof(<get_bindings>d__9))]
		 get { } //Length: 128
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		 get { } //Length: 96
	}

	public Nullable<ReadOnlyArray<InputDevice>> devices
	{
		 get { } //Length: 52
		 set { } //Length: 68
	}

	public bool enabled
	{
		 get { } //Length: 408
	}

	public InputAction Item
	{
		 get { } //Length: 128
	}

	public InputActionAsset() { }

	public bool Contains(InputAction action) { }

	public void Disable() { }

	public void Enable() { }

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = null) { }

	public InputAction FindAction(Guid guid) { }

	public InputActionMap FindActionMap(string nameOrId, bool throwIfNotFound = null) { }

	public InputActionMap FindActionMap(Guid id) { }

	public int FindBinding(InputBinding mask, out InputAction action) { }

	public Nullable<InputControlScheme> FindControlScheme(string name) { }

	public int FindControlSchemeIndex(string name) { }

	public static InputActionAsset FromJson(string json) { }

	public ReadOnlyArray<InputActionMap> get_actionMaps() { }

	public Nullable<InputBinding> get_bindingMask() { }

	[IteratorStateMachine(typeof(<get_bindings>d__9))]
	public IEnumerable<InputBinding> get_bindings() { }

	public ReadOnlyArray<InputControlScheme> get_controlSchemes() { }

	public Nullable<ReadOnlyArray<InputDevice>> get_devices() { }

	public bool get_enabled() { }

	public InputAction get_Item(string actionNameOrId) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__33))]
	public IEnumerator<InputAction> GetEnumerator() { }

	internal bool IsEmpty() { }

	public bool IsUsableWithDevice(InputDevice device) { }

	public void LoadFromJson(string json) { }

	internal void MarkAsDirty() { }

	internal void MigrateJson(ref ReadFileJson parsedJson) { }

	private void OnDestroy() { }

	internal void OnSetupChanged() { }

	internal void OnWantToChangeSetup() { }

	private void ReResolveIfNecessary(bool fullResolve) { }

	internal void ResolveBindingsIfNecessary() { }

	public void set_bindingMask(Nullable<InputBinding> value) { }

	public void set_devices(Nullable<ReadOnlyArray<InputDevice>> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public string ToJson() { }

}

