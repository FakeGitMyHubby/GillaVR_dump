namespace UnityEngine.UIElements;

internal class Panel : BaseVisualElementPanel
{
	private static ProfilerMarker s_MarkerPickAll; //Field offset: 0x0
	private static LoadResourceFunction <loadResourceFunc>k__BackingField; //Field offset: 0x8
	private static TimeMsFunction <TimeSinceStartup>k__BackingField; //Field offset: 0x10
	private static Action<Panel> beforeAnyRepaint; //Field offset: 0x18
	private VisualElement m_RootContainer; //Field offset: 0x110
	private VisualTreeUpdater m_VisualTreeUpdater; //Field offset: 0x118
	private IStylePropertyAnimationSystem m_StylePropertyAnimationSystem; //Field offset: 0x120
	private string m_PanelName; //Field offset: 0x128
	private uint m_Version; //Field offset: 0x130
	private uint m_RepaintVersion; //Field offset: 0x134
	private uint m_HierarchyVersion; //Field offset: 0x138
	private uint m_LastTickedHierarchyVersion; //Field offset: 0x13C
	private ProfilerMarker m_MarkerPrepareRepaint; //Field offset: 0x140
	private ProfilerMarker m_MarkerRender; //Field offset: 0x148
	private ProfilerMarker m_MarkerValidateLayout; //Field offset: 0x150
	private ProfilerMarker m_MarkerTickScheduledActions; //Field offset: 0x158
	protected ProfilerMarker m_MarkerTickScheduledActionsPreLayout; //Field offset: 0x160
	protected ProfilerMarker m_MarkerTickScheduledActionsPostLayout; //Field offset: 0x168
	private ProfilerMarker m_MarkerPanelChangeReceiver; //Field offset: 0x170
	private EventDispatcher <dispatcher>k__BackingField; //Field offset: 0x178
	private ScriptableObject <ownerObject>k__BackingField; //Field offset: 0x180
	private readonly ContextType <contextType>k__BackingField; //Field offset: 0x188
	private SavePersistentViewData <saveViewData>k__BackingField; //Field offset: 0x190
	private GetViewDataDictionary <getViewDataDictionary>k__BackingField; //Field offset: 0x198
	private FocusController <focusController>k__BackingField; //Field offset: 0x1A0
	private EventInterests <IMGUIEventInterests>k__BackingField; //Field offset: 0x1A8
	private bool m_JustReceivedFocus; //Field offset: 0x1AB
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x1B0
	private IMGUIContainer <rootIMGUIContainer>k__BackingField; //Field offset: 0x1B8
	private AtlasBase m_Atlas; //Field offset: 0x1C0
	private bool m_ValidatingLayout; //Field offset: 0x1C8

	public override AtlasBase atlas
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public override ContextType contextType
	{
		 get { } //Length: 8
	}

	public sealed override EventDispatcher dispatcher
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public sealed override FocusController focusController
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public override GetViewDataDictionary getViewDataDictionary
	{
		 get { } //Length: 8
	}

	internal override uint hierarchyVersion
	{
		 get { } //Length: 8
	}

	public override EventInterests IMGUIEventInterests
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	private static LoadResourceFunction loadResourceFunc
	{
		 get { } //Length: 88
	}

	internal string name
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public override ScriptableObject ownerObject
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public IDebugPanelChangeReceiver panelChangeReceiver
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	internal override uint repaintVersion
	{
		 get { } //Length: 8
	}

	public override IMGUIContainer rootIMGUIContainer
	{
		 get { } //Length: 8
	}

	public override SavePersistentViewData saveViewData
	{
		 get { } //Length: 8
	}

	internal override IStylePropertyAnimationSystem styleAnimationSystem
	{
		 get { } //Length: 8
		 set { } //Length: 364
	}

	internal static TimeMsFunction TimeSinceStartup
	{
		 get { } //Length: 88
	}

	internal override uint version
	{
		 get { } //Length: 8
	}

	public sealed override VisualElement visualTree
	{
		 get { } //Length: 8
	}

	private static Panel() { }

	public Panel(ScriptableObject ownerObject, ContextType contextType, EventDispatcher dispatcher) { }

	internal static Vector2Int <Pick>g__PixelOf|98_0(Vector2 p) { }

	public override void ApplyStyles() { }

	internal void Blur() { }

	private void CreateMarkers() { }

	protected override void Dispose(bool disposing) { }

	internal void Focus() { }

	public override AtlasBase get_atlas() { }

	public override ContextType get_contextType() { }

	public sealed override EventDispatcher get_dispatcher() { }

	public sealed override FocusController get_focusController() { }

	public override GetViewDataDictionary get_getViewDataDictionary() { }

	internal override uint get_hierarchyVersion() { }

	public override EventInterests get_IMGUIEventInterests() { }

	private static LoadResourceFunction get_loadResourceFunc() { }

	internal string get_name() { }

	public override ScriptableObject get_ownerObject() { }

	public IDebugPanelChangeReceiver get_panelChangeReceiver() { }

	internal override uint get_repaintVersion() { }

	public override IMGUIContainer get_rootIMGUIContainer() { }

	public override SavePersistentViewData get_saveViewData() { }

	internal override IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	internal static TimeMsFunction get_TimeSinceStartup() { }

	internal override uint get_version() { }

	public sealed override VisualElement get_visualTree() { }

	internal override IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	internal static Object LoadResource(string pathName, Type type, float dpiScaling) { }

	internal override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	private static VisualElement PerformPickNative(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = null) { }

	public override VisualElement Pick(Vector2 point, int pointerId) { }

	internal static VisualElement PickAll(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = null) { }

	public override VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	public override void Render() { }

	public override void Repaint(Event e) { }

	public override void set_atlas(AtlasBase value) { }

	public sealed override void set_dispatcher(EventDispatcher value) { }

	public sealed override void set_focusController(FocusController value) { }

	public override void set_IMGUIEventInterests(EventInterests value) { }

	internal void set_name(string value) { }

	protected override void set_ownerObject(ScriptableObject value) { }

	public void set_panelChangeReceiver(IDebugPanelChangeReceiver value) { }

	internal override void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	internal override void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	public override void TickSchedulingUpdaters() { }

	public override void UpdateAnimations() { }

	public override void UpdateBindings() { }

	public override void UpdateDataBinding() { }

	public override void UpdateForRepaint() { }

	public void ValidateFocus() { }

	public override void ValidateLayout() { }

}

