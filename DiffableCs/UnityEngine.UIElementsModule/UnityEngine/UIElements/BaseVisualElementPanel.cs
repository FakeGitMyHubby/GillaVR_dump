namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule", "UnityEditor.VectorGraphicsModule", "UnityEditor.GraphToolkitModule"})]
internal abstract class BaseVisualElementPanel : T, T2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T> <>9__6_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.ctor>b__6_0() { }

	}

	internal static readonly Dictionary<UnmanagedDataHandle, BaseVisualElementPanel> PanelsByHandle; //Field offset: 0x0
	internal static readonly Vector2 s_OutsidePanelCoordinates; //Field offset: 0x8
	[CompilerGenerated]
	private Action<BaseVisualElementPanel> panelDisposed; //Field offset: 0x10
	internal readonly Dictionary<UnmanagedDataHandle, VisualElement> MemberElementsByHandle; //Field offset: 0x18
	private UIElementsBridge m_UIElementsBridge; //Field offset: 0x20
	private float m_Scale; //Field offset: 0x28
	internal LayoutConfig layoutConfig; //Field offset: 0x30
	private float m_PixelsPerPoint; //Field offset: 0x70
	[CompilerGenerated]
	private float <referenceSpritePixelsPerUnit>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private PanelClearSettings <clearSettings>k__BackingField; //Field offset: 0x78
	internal IPanelRenderer panelRenderer; //Field offset: 0x90
	[CompilerGenerated]
	private RepaintData <repaintData>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ICursorManager <cursorManager>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ContextualMenuManager <contextualMenuManager>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private DataBindingManager <dataBindingManager>k__BackingField; //Field offset: 0xB0
	private TimerEventScheduler m_Scheduler; //Field offset: 0xB8
	private TimeFunction m_TimeSinceStartupFunc; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0xC8
	internal ElementUnderPointer m_TopElementUnderPointers; //Field offset: 0xD0
	[CompilerGenerated]
	private Action isFlatChanged; //Field offset: 0xD8
	protected bool m_DrawsInCameras; //Field offset: 0xE0
	[CompilerGenerated]
	private Action atlasChanged; //Field offset: 0xE8
	[CompilerGenerated]
	private HierarchyEvent hierarchyChanged; //Field offset: 0xF0
	[CompilerGenerated]
	private Action<IPanel> beforeUpdate; //Field offset: 0xF8
	public readonly Lazy<HashSet<TextElement>> textElementRegistry; //Field offset: 0x100
	internal Func<AbstractGenericMenu> CreateMenuFunctor; //Field offset: 0x108

	internal event Action atlasChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal event HierarchyEvent hierarchyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal event Action isFlatChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public abstract AtlasBase atlas
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal PanelClearSettings clearSettings
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	public abstract ContextType contextType
	{
		 get { } //Length: 0
	}

	public ContextualMenuManager contextualMenuManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal virtual ICursorManager cursorManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal virtual DataBindingManager dataBindingManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public abstract EventDispatcher dispatcher
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal bool drawsInCameras
	{
		 get { } //Length: 8
	}

	public bool duringLayoutPhase
	{
		 get { } //Length: 32
		 set { } //Length: 116
	}

	public abstract FocusController focusController
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract GetViewDataDictionary getViewDataDictionary
	{
		 get { } //Length: 0
	}

	internal abstract uint hierarchyVersion
	{
		 get { } //Length: 0
	}

	public abstract EventInterests IMGUIEventInterests
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool isDirty
	{
		 get { } //Length: 72
	}

	public bool isFlat
	{
		 get { } //Length: 32
		 set { } //Length: 140
	}

	public abstract ScriptableObject ownerObject
	{
		 get { } //Length: 0
		protected set { } //Length: 0
	}

	public float referenceSpritePixelsPerUnit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal virtual RepaintData repaintData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal abstract uint repaintVersion
	{
		 get { } //Length: 0
	}

	public abstract IMGUIContainer rootIMGUIContainer
	{
		 get { } //Length: 0
	}

	public abstract SavePersistentViewData saveViewData
	{
		 get { } //Length: 0
	}

	internal float scale
	{
		 get { } //Length: 8
		 set { } //Length: 260
	}

	public float scaledPixelsPerPoint
	{
		 get { } //Length: 16
	}

	internal TimerEventScheduler scheduler
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
		 get { } //Length: 120
	}

	internal abstract IStylePropertyAnimationSystem styleAnimationSystem
	{
		 get { } //Length: 0
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 set { } //Length: 0
	}

	internal TimeFunction TimeSinceStartupFunc
	{
		 get { } //Length: 8
	}

	internal PanelTransformFlags transformFlags
	{
		 get { } //Length: 12
	}

	internal UIElementsBridge uiElementsBridge
	{
		 get { } //Length: 88
	}

	internal abstract uint version
	{
		 get { } //Length: 0
	}

	public abstract VisualElement visualTree
	{
		 get { } //Length: 0
	}

	private static BaseVisualElementPanel() { }

	protected BaseVisualElementPanel() { }

	[CompilerGenerated]
	internal void add_atlasChanged(Action value) { }

	[CompilerGenerated]
	internal void add_hierarchyChanged(HierarchyEvent value) { }

	[CompilerGenerated]
	internal void add_isFlatChanged(Action value) { }

	public abstract void ApplyStyles() { }

	internal void ClearCachedElementUnderPointer(int pointerId, EventBase triggerEvent) { }

	internal bool CommitElementUnderPointers() { }

	internal static double DefaultTimeSinceStartup() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public abstract AtlasBase get_atlas() { }

	[CompilerGenerated]
	internal PanelClearSettings get_clearSettings() { }

	public abstract ContextType get_contextType() { }

	[CompilerGenerated]
	public ContextualMenuManager get_contextualMenuManager() { }

	[CompilerGenerated]
	internal virtual ICursorManager get_cursorManager() { }

	[CompilerGenerated]
	internal virtual DataBindingManager get_dataBindingManager() { }

	public abstract EventDispatcher get_dispatcher() { }

	[CompilerGenerated]
	internal bool get_disposed() { }

	internal bool get_drawsInCameras() { }

	public bool get_duringLayoutPhase() { }

	public abstract FocusController get_focusController() { }

	public abstract GetViewDataDictionary get_getViewDataDictionary() { }

	internal abstract uint get_hierarchyVersion() { }

	public abstract EventInterests get_IMGUIEventInterests() { }

	public bool get_isDirty() { }

	public bool get_isFlat() { }

	public abstract ScriptableObject get_ownerObject() { }

	[CompilerGenerated]
	public float get_referenceSpritePixelsPerUnit() { }

	[CompilerGenerated]
	internal virtual RepaintData get_repaintData() { }

	internal abstract uint get_repaintVersion() { }

	public abstract IMGUIContainer get_rootIMGUIContainer() { }

	public abstract SavePersistentViewData get_saveViewData() { }

	internal float get_scale() { }

	public float get_scaledPixelsPerPoint() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal TimerEventScheduler get_scheduler() { }

	internal abstract IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	internal TimeFunction get_TimeSinceStartupFunc() { }

	internal PanelTransformFlags get_transformFlags() { }

	internal UIElementsBridge get_uiElementsBridge() { }

	internal abstract uint get_version() { }

	public abstract VisualElement get_visualTree() { }

	internal VisualElement GetMemberElementFromHandle(UnmanagedDataHandle elementHandle) { }

	internal static VisualElement GetPanelElementFromHandle(UnmanagedDataHandle elementHandle) { }

	internal static BaseVisualElementPanel GetPanelFromHandle(UnmanagedDataHandle panelHandle) { }

	internal VisualElement GetTopElementUnderPointer(int pointerId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	protected void InvokeAtlasChanged() { }

	internal void InvokeBeforeUpdate() { }

	internal void InvokeHierarchyChanged(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	internal abstract void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag) { }

	public abstract VisualElement Pick(Vector2 point, int pointerId) { }

	public abstract VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	internal VisualElement RecomputeTopElementUnderPointer(int pointerId, Vector2 pointerPos, EventBase triggerEvent) { }

	[CompilerGenerated]
	internal void remove_atlasChanged(Action value) { }

	[CompilerGenerated]
	internal void remove_hierarchyChanged(HierarchyEvent value) { }

	[CompilerGenerated]
	internal void remove_isFlatChanged(Action value) { }

	internal void RemoveElementFromPointerCache(VisualElement e) { }

	public virtual void Render() { }

	public abstract void Repaint(Event e) { }

	internal void SendEvent(EventBase e, DispatchMode dispatchMode = null) { }

	public abstract void set_atlas(AtlasBase value) { }

	[CompilerGenerated]
	internal void set_clearSettings(PanelClearSettings value) { }

	[CompilerGenerated]
	internal void set_contextualMenuManager(ContextualMenuManager value) { }

	[CompilerGenerated]
	internal virtual void set_cursorManager(ICursorManager value) { }

	[CompilerGenerated]
	internal virtual void set_dataBindingManager(DataBindingManager value) { }

	public abstract void set_dispatcher(EventDispatcher value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public void set_duringLayoutPhase(bool value) { }

	public abstract void set_focusController(FocusController value) { }

	public abstract void set_IMGUIEventInterests(EventInterests value) { }

	public void set_isFlat(bool value) { }

	protected abstract void set_ownerObject(ScriptableObject value) { }

	[CompilerGenerated]
	public void set_referenceSpritePixelsPerUnit(float value) { }

	[CompilerGenerated]
	internal virtual void set_repaintData(RepaintData value) { }

	internal void set_scale(float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	internal void SetSpecializedHierarchyFlagsUpdater() { }

	internal void SetTopElementUnderPointer(int pointerId, VisualElement element, EventBase triggerEvent) { }

	internal void SetTopElementUnderPointer(int pointerId, VisualElement element, Vector2 position) { }

	internal abstract void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	public abstract void TickSchedulingUpdaters() { }

	public long TimeSinceStartupMs() { }

	public double TimeSinceStartupSeconds() { }

	public abstract void UpdateAnimations() { }

	public abstract void UpdateBindings() { }

	public abstract void UpdateDataBinding() { }

	internal bool UpdateElementUnderPointers() { }

	public abstract void UpdateForRepaint() { }

	public abstract void ValidateLayout() { }

}

