namespace UnityEngine.InputSystem;

public struct InputControlScheme : T
{
	public struct DeviceJson
	{
		public string devicePath; //Field offset: 0x0
		public bool isOptional; //Field offset: 0x8
		public bool isOR; //Field offset: 0x9

		public static DeviceJson From(DeviceRequirement requirement) { }

		public DeviceRequirement ToDeviceEntry() { }

	}

	public struct DeviceRequirement : T11
	{
		private struct Enumerator : T10, T, T11
		{
			internal int m_Index; //Field offset: 0x0
			internal DeviceRequirement[] m_Requirements; //Field offset: 0x8
			internal InputControlList<InputControl> m_Controls; //Field offset: 0x10

			public Match Current
			{
				 get { } //Length: 192
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 96
			}

			public void Dispose() { }

			public Match get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

			private object System.Collections.IEnumerator.get_Current() { }

		}

		[SerializeField]
		internal string m_ControlPath; //Field offset: 0x0
		[SerializeField]
		internal Flags m_Flags; //Field offset: 0x8

		public string controlPath
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool isAND
		{
			 get { } //Length: 16
			 set { } //Length: 32
		}

		public bool isOptional
		{
			 get { } //Length: 12
			 set { } //Length: 16
		}

		public bool isOR
		{
			 get { } //Length: 12
			 set { } //Length: 32
		}

		public bool Equals(DeviceRequirement other) { }

		public override bool Equals(object obj) { }

		public string get_controlPath() { }

		public bool get_isAND() { }

		public bool get_isOptional() { }

		public bool get_isOR() { }

		public override int GetHashCode() { }

		public static bool op_Equality(DeviceRequirement left, DeviceRequirement right) { }

		public static bool op_Inequality(DeviceRequirement left, DeviceRequirement right) { }

		public void set_controlPath(string value) { }

		public void set_isAND(bool value) { }

		public void set_isOptional(bool value) { }

		public void set_isOR(bool value) { }

		public override string ToString() { }

	}

	[DefaultMember("Item")]
	public struct MatchResult : T, T11, T
	{
		[CompilerGenerated]
		private sealed class <get_controls>d__2 : T10, T, T10, T, T10
		{
			private int <>1__state; //Field offset: 0x10
			private PartBinding <>2__current; //Field offset: 0x18
			private int <>l__initialThreadId; //Field offset: 0x28
			public InputBindingCompositeContext <>4__this; //Field offset: 0x30
			public InputBindingCompositeContext <>3__<>4__this; //Field offset: 0x40
			private int <totalBindingCount>5__2; //Field offset: 0x50
			private int <bindingIndex>5__3; //Field offset: 0x54
			private BindingState <bindingState>5__4; //Field offset: 0x58
			private int <controlStartIndex>5__5; //Field offset: 0x78
			private int <i>5__6; //Field offset: 0x7C

			private PartBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBindingCompositeContext.PartBinding>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 12
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 92
			}

			[DebuggerHidden]
			public <get_controls>d__2(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private IEnumerator<PartBinding> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputBindingCompositeContext.PartBinding>.GetEnumerator() { }

			[DebuggerHidden]
			private PartBinding System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputBindingCompositeContext.PartBinding>.get_Current() { }

			[DebuggerHidden]
			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		public struct Match
		{
			internal int m_RequirementIndex; //Field offset: 0x0
			internal DeviceRequirement[] m_Requirements; //Field offset: 0x8
			internal InputControlList<InputControl> m_Controls; //Field offset: 0x10

			public InputControl control
			{
				 get { } //Length: 76
			}

			public InputDevice device
			{
				 get { } //Length: 24
			}

			public bool isOptional
			{
				 get { } //Length: 20
			}

			public DeviceRequirement requirement
			{
				 get { } //Length: 52
			}

			public int requirementIndex
			{
				 get { } //Length: 8
			}

			public InputControl get_control() { }

			public InputDevice get_device() { }

			public bool get_isOptional() { }

			public DeviceRequirement get_requirement() { }

			public int get_requirementIndex() { }

		}

		internal enum Result : int
		{
			AllSatisfied = null,
			MissingRequired = null,
			MissingOptional = null,
		}

		internal Result m_Result; //Field offset: 0x0
		internal float m_Score; //Field offset: 0x4
		internal InputControlList<InputDevice> m_Devices; //Field offset: 0x8
		internal InputControlList<InputControl> m_Controls; //Field offset: 0x28
		internal DeviceRequirement[] m_Requirements; //Field offset: 0x48

		public InputControlList<InputDevice> devices
		{
			 get { } //Length: 316
		}

		public bool hasMissingOptionalDevices
		{
			 get { } //Length: 16
		}

		public bool hasMissingRequiredDevices
		{
			 get { } //Length: 16
		}

		public bool isSuccessfulMatch
		{
			 get { } //Length: 16
		}

		public Match Item
		{
			 get { } //Length: 196
		}

		public float score
		{
			 get { } //Length: 8
		}

		public void Dispose() { }

		public InputControlList<InputDevice> get_devices() { }

		public bool get_hasMissingOptionalDevices() { }

		public bool get_hasMissingRequiredDevices() { }

		public bool get_isSuccessfulMatch() { }

		public Match get_Item(int index) { }

		public float get_score() { }

		public IEnumerator<Match> GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[SerializeField]
	internal string m_Name; //Field offset: 0x0
	[SerializeField]
	internal string m_BindingGroup; //Field offset: 0x8
	[SerializeField]
	internal DeviceRequirement[] m_DeviceRequirements; //Field offset: 0x10

	public string bindingGroup
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReadOnlyArray<DeviceRequirement> deviceRequirements
	{
		 get { } //Length: 96
	}

	public string name
	{
		 get { } //Length: 8
	}

	public InputControlScheme(string name, IEnumerable<DeviceRequirement> devices = null, string bindingGroup = null) { }

	public override bool Equals(object obj) { }

	public bool Equals(InputControlScheme other) { }

	public static Nullable<InputControlScheme> FindControlSchemeForDevice(InputDevice device, TSchemes schemes) { }

	public static Nullable<InputControlScheme> FindControlSchemeForDevices(TDevices devices, TSchemes schemes, InputDevice mustIncludeDevice = null, bool allowUnsuccesfulMatch = null) { }

	public static bool FindControlSchemeForDevices(TDevices devices, TSchemes schemes, out InputControlScheme controlScheme, out MatchResult matchResult, InputDevice mustIncludeDevice = null, bool allowUnsuccessfulMatch = null) { }

	public string get_bindingGroup() { }

	public ReadOnlyArray<DeviceRequirement> get_deviceRequirements() { }

	public string get_name() { }

	public override int GetHashCode() { }

	public static bool op_Equality(InputControlScheme left, InputControlScheme right) { }

	public static bool op_Inequality(InputControlScheme left, InputControlScheme right) { }

	public MatchResult PickDevicesFrom(TDevices devices, InputDevice favorDevice = null) { }

	public void set_bindingGroup(string value) { }

	internal void SetNameAndBindingGroup(string name, string bindingGroup = null) { }

	public bool SupportsDevice(InputDevice device) { }

	public override string ToString() { }

}

