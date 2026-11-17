namespace UnityEngine.Rendering;

public sealed class DebugManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<bool> <>9__62_0; //Field offset: 0x8
		public static Action <>9__62_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal DebugManager <.cctor>b__88_0() { }

		internal void <.ctor>b__62_0(bool <p0>) { }

		internal void <.ctor>b__62_1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Type type; //Field offset: 0x0
		public Func<MemberInfo, bool> <>9__0; //Field offset: 0x0

		public <>c__DisplayClass6_0() { }

		internal bool <GetProfilerIdsToDisplay>b__0(MemberInfo m) { }

	}

	public enum UIMode : int
	{
		EditorMode = null,
		RuntimeMode = null,
	}

	private class UIState
	{
		public UIMode mode; //Field offset: 0x10
		private bool m_Open; //Field offset: 0x14

		public bool open
		{
			 get { } //Length: 8
			 set { } //Length: 148
		}

		public UIState() { }

		public bool get_open() { }

		public void set_open(bool value) { }

	}

	private const string k_EnableDebug = null; //Field offset: 0x0
	private const string k_AnyTouch = null; //Field offset: 0x0
	private const string k_MultiplierBtn = null; //Field offset: 0x0
	private const string k_DPadHorizontal = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<UIMode, bool> windowStateChanged; //Field offset: 0x0
	private const string k_DebugNextBtn = null; //Field offset: 0x0
	private const string k_DebugPreviousBtn = null; //Field offset: 0x0
	private const string k_ResetBtn = null; //Field offset: 0x0
	private const string k_PersistentBtn = null; //Field offset: 0x0
	private static readonly Lazy<DebugManager> s_Instance; //Field offset: 0x8
	private readonly InputActionMap m_DebugMenuEnableActions; //Field offset: 0x10
	private readonly InputActionMap m_DebugMenuActions; //Field offset: 0x18
	private InputAction m_MultiplierAction; //Field offset: 0x20
	private readonly UIState m_EditorUIState; //Field offset: 0x28
	private bool m_EnableRuntimeUI; //Field offset: 0x30
	private readonly UIState m_RuntimeUIState; //Field offset: 0x38
	private ReadOnlyCollection<Panel> m_ReadOnlyPanels; //Field offset: 0x40
	private readonly List<Panel> m_Panels; //Field offset: 0x48
	[CompilerGenerated]
	private Action<bool> onDisplayRuntimeUIChanged; //Field offset: 0x50
	[CompilerGenerated]
	private Action onSetDirty; //Field offset: 0x58
	[CompilerGenerated]
	private Action resetData; //Field offset: 0x60
	public bool refreshEditorRequested; //Field offset: 0x68
	private string m_RequestedPanel; //Field offset: 0x70
	[CompilerGenerated]
	private Widget <selectedWidget>k__BackingField; //Field offset: 0x78

	public event Action<bool> onDisplayRuntimeUIChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action onSetDirty
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private event Action resetData
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public static event Action<UIMode, bool> windowStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 240
		[CompilerGenerated]
		 remove { } //Length: 240
	}

	public bool displayEditorUI
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public bool displayPersistentRuntimeUI
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public bool displayRuntimeUI
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public bool enableRuntimeUI
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public static DebugManager instance
	{
		 get { } //Length: 120
	}

	public bool isAnyDebugUIActive
	{
		 get { } //Length: 8
	}

	public ReadOnlyCollection<Panel> panels
	{
		 get { } //Length: 36
	}

	internal Widget selectedWidget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static DebugManager() { }

	private DebugManager() { }

	[CompilerGenerated]
	private void <RegisterDebugInputs>b__14_0(CallbackContext _) { }

	[CompilerGenerated]
	private void <RegisterDebugInputs>b__14_1(CallbackContext ctx) { }

	[CompilerGenerated]
	public void add_onDisplayRuntimeUIChanged(Action<bool> value) { }

	[CompilerGenerated]
	public void add_onSetDirty(Action value) { }

	[CompilerGenerated]
	private void add_resetData(Action value) { }

	[CompilerGenerated]
	public static void add_windowStateChanged(Action<UIMode, bool> value) { }

	internal void DisableInputCallbacks() { }

	internal void EnableInputCallbacks() { }

	public int FindPanelIndex(string displayName) { }

	internal void ForEachWidget(Action<Widget> action) { }

	private void ForEachWidgetInContainer(Widget widget, Action<Widget> action) { }

	public bool get_displayEditorUI() { }

	public bool get_displayPersistentRuntimeUI() { }

	public bool get_displayRuntimeUI() { }

	public bool get_enableRuntimeUI() { }

	public static DebugManager get_instance() { }

	public bool get_isAnyDebugUIActive() { }

	public ReadOnlyCollection<Panel> get_panels() { }

	[CompilerGenerated]
	internal Widget get_selectedWidget() { }

	private Widget GetItem(string queryPath, IContainer container) { }

	public Widget GetItem(string queryPath) { }

	public Widget[] GetItems(Flags flags) { }

	internal Widget[] GetItemsFromContainer(Flags flags, IContainer container) { }

	private int GetMaxPinnedIndex(Container container) { }

	public Panel GetPanel(string displayName, bool createIfNull = null, int groupIndex = null, bool overrideIfExist = null) { }

	internal string GetRequestedEditorWindowPanel() { }

	[Obsolete("This method is unused. #from(6000.5)")]
	public int GetState() { }

	private void OnPanelDirty(Panel panel) { }

	[Obsolete("Method is obsolete. Use PanelDisplayName instead. #from(6000.4) (UnityUpgradable) -> PanelDisplayName", True)]
	public string PanelDiplayName(int panelIndex) { }

	public string PanelDisplayName(int panelIndex) { }

	public int PanelIndex(string displayName) { }

	[Obsolete("This method is obsolete. #from(6000.5)")]
	public void ReDrawOnScreenDebug() { }

	public void RefreshEditor() { }

	public void RegisterData(IDebugData data) { }

	private void RegisterDebugInputs() { }

	[CompilerGenerated]
	public void remove_onDisplayRuntimeUIChanged(Action<bool> value) { }

	[CompilerGenerated]
	public void remove_onSetDirty(Action value) { }

	[CompilerGenerated]
	private void remove_resetData(Action value) { }

	[CompilerGenerated]
	public static void remove_windowStateChanged(Action<UIMode, bool> value) { }

	public void RemovePanel(Panel panel) { }

	public void RemovePanel(string displayName) { }

	public void RequestEditorWindowPanel(string panelName) { }

	[Obsolete("Use RequestEditorWindowPanelName instead. #from(6000.5)")]
	public void RequestEditorWindowPanelIndex(int index) { }

	public void Reset() { }

	public void set_displayEditorUI(bool value) { }

	public void set_displayPersistentRuntimeUI(bool value) { }

	public void set_displayRuntimeUI(bool value) { }

	public void set_enableRuntimeUI(bool value) { }

	[CompilerGenerated]
	internal void set_selectedWidget(Widget value) { }

	[Obsolete("Use DebugManager.instance.displayEditorUI property instead. #from(2023.1)")]
	public void ToggleEditorUI(bool open) { }

	internal void TogglePersistent() { }

	private void TogglePersistent(Widget widget, Nullable<int> forceTupleIndex = null) { }

	private void ToggleRuntimeUI() { }

	public void UnregisterData(IDebugData data) { }

	private void UpdateReadOnlyCollection() { }

}

