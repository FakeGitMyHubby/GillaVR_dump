namespace UnityEngine.UIElements;

[DefaultMember("Item")]
public class VisualElement : Focusable, T2, T, T2, T
{
	private abstract class BaseVisualElementScheduledItem : ScheduledItem, T2
	{
		[CompilerGenerated]
		private VisualElement <element>k__BackingField; //Field offset: 0x38
		public TimerEventScheduler scheduler; //Field offset: 0x40
		[CompilerGenerated]
		private bool <isActive>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		private bool <isDetaching>k__BackingField; //Field offset: 0x49
		private readonly EventCallback<AttachToPanelEvent> m_OnAttachToPanelCallback; //Field offset: 0x50
		private readonly EventCallback<DetachFromPanelEvent> m_OnDetachFromPanelCallback; //Field offset: 0x58

		public VisualElement element
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool isActive
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool isDetaching
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public bool isScheduled
		{
			 get { } //Length: 16
		}

		protected BaseVisualElementScheduledItem(VisualElement handler) { }

		public bool CanBeActivated() { }

		public IVisualElementScheduledItem Every(long intervalMs) { }

		public void ExecuteLater(long delayMs) { }

		[CompilerGenerated]
		public VisualElement get_element() { }

		[CompilerGenerated]
		public bool get_isActive() { }

		[CompilerGenerated]
		public bool get_isDetaching() { }

		public bool get_isScheduled() { }

		private void OnElementAttachToPanelCallback(AttachToPanelEvent evt) { }

		private void OnElementDetachFromPanelCallback(DetachFromPanelEvent evt) { }

		internal override void OnItemUnscheduled() { }

		public void OnPanelActivate() { }

		public void OnPanelDeactivate() { }

		public void Pause() { }

		public void Resume() { }

		private void SendActivation() { }

		private void SendDeactivation() { }

		[CompilerGenerated]
		private void set_element(VisualElement value) { }

		[CompilerGenerated]
		private void set_isActive(bool value) { }

		[CompilerGenerated]
		private void set_isDetaching(bool value) { }

		private void SetActive(bool action) { }

		public IVisualElementScheduledItem StartingIn(long delayMs) { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct CustomStyleAccess
	{
		private CustomPropertyListRef m_CustomProperties; //Field offset: 0x0
		private float m_DpiScaling; //Field offset: 0x8

		public CustomStyleAccess(VisualElement self) { }

		private static void LogCustomPropertyWarning(string propertyName, StyleValueType valueType, StylePropertyValue customProp) { }

		public bool TryGetValue(CustomStyleProperty<float> property, out float value) { }

		public bool TryGetValue(CustomStyleProperty<Color> property, out Color value) { }

		private bool TryGetValue(string propertyName, StyleValueType valueType, out StylePropertyValue customProp) { }

	}

	internal struct DefaultEventInterests
	{
		public int DefaultActionCategories; //Field offset: 0x0
		public int DefaultActionAtTargetCategories; //Field offset: 0x4
		public int HandleEventTrickleDownCategories; //Field offset: 0x8
		public int HandleEventBubbleUpCategories; //Field offset: 0xC

	}

	[DefaultMember("Item")]
	public struct Hierarchy
	{
		private readonly VisualElement m_Owner; //Field offset: 0x0

		public int childCount
		{
			 get { } //Length: 80
		}

		internal List<VisualElement> children
		{
			 get { } //Length: 24
		}

		public VisualElement Item
		{
			 get { } //Length: 96
		}

		public VisualElement parent
		{
			 get { } //Length: 24
		}

		internal Hierarchy(VisualElement element) { }

		[CompilerGenerated]
		internal static void <Clear>g__ClearInternal|13_0(Hierarchy hierarchy, bool clearNativeData = null) { }

		public void Add(VisualElement child) { }

		public IEnumerable<VisualElement> Children() { }

		public void Clear() { }

		public void Clear(VisualElementClearOptions options) { }

		public VisualElement ElementAt(int index) { }

		public override bool Equals(object obj) { }

		public bool Equals(Hierarchy other) { }

		public int get_childCount() { }

		internal List<VisualElement> get_children() { }

		public VisualElement get_Item(int key) { }

		public VisualElement get_parent() { }

		public override int GetHashCode() { }

		public int IndexOf(VisualElement element) { }

		public void Insert(int index, VisualElement child) { }

		public static bool op_Equality(Hierarchy x, Hierarchy y) { }

		private void PutChildAtIndex(VisualElement child, int index) { }

		private void ReleaseChildList() { }

		public void Remove(VisualElement child) { }

		public void RemoveAt(int index) { }

		private void RemoveChildAtIndex(int index) { }

		private void SetParent(VisualElement value) { }

		private void SetParent(VisualElement value, List<VisualElement> selfAndDescendants) { }

		private void ValidateElementCanBeModified() { }

	}

	private abstract class InlineStyleMaterialDefinitionProperty
	{

		protected InlineStyleMaterialDefinitionProperty() { }

	}

	public enum MeasureMode : int
	{
		Undefined = null,
		Exactly = null,
		AtMost = null,
	}

	private class SimpleScheduledItem
	{

		public SimpleScheduledItem(VisualElement handler, Action updateEvent) { }

		public override void PerformTimerUpdate(TimerState state) { }

	}

	private class TimerStateScheduledItem
	{

		public TimerStateScheduledItem(VisualElement handler, Action<TimerState> updateEvent) { }

		public override void PerformTimerUpdate(TimerState state) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal class TypeData
	{
		[CompilerGenerated]
		private readonly Type <type>k__BackingField; //Field offset: 0x10
		private readonly DefaultEventInterests m_DefaultEventInterests; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <hasContainsPoint>k__BackingField; //Field offset: 0x28
		private string m_FullTypeName; //Field offset: 0x30
		private string m_TypeName; //Field offset: 0x38

		internal DefaultEventInterests defaultEventInterests
		{
			 get { } //Length: 12
		}

		public string fullTypeName
		{
			 get { } //Length: 92
		}

		internal bool hasContainsPoint
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public Type type
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public string typeName
		{
			 get { } //Length: 184
		}

		public TypeData(Type type) { }

		internal DefaultEventInterests get_defaultEventInterests() { }

		public string get_fullTypeName() { }

		[CompilerGenerated]
		internal bool get_hasContainsPoint() { }

		[CompilerGenerated]
		public Type get_type() { }

		public string get_typeName() { }

	}

	private abstract class VisualElementScheduledItem`1 : BaseVisualElementScheduledItem
	{
		public ActionType updateEvent; //Field offset: 0x0

		public VisualElementScheduledItem`1(VisualElement handler, ActionType upEvent) { }

	}

	internal static uint s_NextId; //Field offset: 0x0
	private static List<string> s_EmptyClassList; //Field offset: 0x8
	internal static readonly PropertyName userDataPropertyKey; //Field offset: 0x10
	public static readonly string disabledUssClassName; //Field offset: 0x18
	internal static int s_FinalizerCount; //Field offset: 0x20
	private static readonly ProfilerMarker k_GenerateVisualContentMarker; //Field offset: 0x28
	internal static readonly BindingId childCountProperty; //Field offset: 0x30
	internal static readonly BindingId contentRectProperty; //Field offset: 0xC8
	internal static readonly BindingId dataSourcePathProperty; //Field offset: 0x160
	internal static readonly BindingId dataSourceProperty; //Field offset: 0x1F8
	internal static readonly BindingId disablePlayModeTintProperty; //Field offset: 0x290
	internal static readonly BindingId enabledInHierarchyProperty; //Field offset: 0x328
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static readonly BindingId enabledSelfProperty; //Field offset: 0x3C0
	internal static readonly BindingId layoutProperty; //Field offset: 0x458
	internal static readonly BindingId languageDirectionProperty; //Field offset: 0x4F0
	internal static readonly BindingId localBoundProperty; //Field offset: 0x588
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static readonly BindingId nameProperty; //Field offset: 0x620
	internal static readonly BindingId panelProperty; //Field offset: 0x6B8
	internal static readonly BindingId pickingModeProperty; //Field offset: 0x750
	internal static readonly BindingId styleSheetsProperty; //Field offset: 0x7E8
	internal static readonly BindingId tooltipProperty; //Field offset: 0x880
	internal static readonly BindingId usageHintsProperty; //Field offset: 0x918
	internal static readonly BindingId userDataProperty; //Field offset: 0x9B0
	internal static readonly BindingId viewDataKeyProperty; //Field offset: 0xA48
	internal static readonly BindingId visibleProperty; //Field offset: 0xAE0
	internal static readonly BindingId visualTreeAssetSourceProperty; //Field offset: 0xB78
	internal static readonly BindingId worldBoundProperty; //Field offset: 0xC10
	internal static readonly BindingId worldTransformProperty; //Field offset: 0xCA8
	private static uint s_NextParentVersion; //Field offset: 0xD40
	private static readonly List<VisualElement> s_EmptyList; //Field offset: 0xD48
	private static readonly Regex s_InternalStyleSheetPath; //Field offset: 0xD50
	internal static readonly PropertyName tooltipPropertyKey; //Field offset: 0xD58
	private static readonly Dictionary<Type, TypeData> s_TypeData; //Field offset: 0xD60
	[CompilerGenerated]
	private int <UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount>k__BackingField; //Field offset: 0x30
	private string m_Name; //Field offset: 0x38
	private List<string> m_ClassList; //Field offset: 0x40
	private Dictionary<PropertyName, object> m_PropertyBag; //Field offset: 0x48
	private VisualElementFlags m_Flags; //Field offset: 0x50
	private string m_ViewDataKey; //Field offset: 0x58
	private RenderHints m_RenderHints; //Field offset: 0x60
	internal Rect lastLayout; //Field offset: 0x64
	internal Rect lastPseudoPadding; //Field offset: 0x74
	internal RenderData renderData; //Field offset: 0x88
	internal RenderData nestedRenderData; //Field offset: 0x90
	internal int insertionIndex; //Field offset: 0x98
	internal PseudoStates triggerPseudoMask; //Field offset: 0x9C
	internal PseudoStates dependencyPseudoMask; //Field offset: 0xA0
	private PseudoStates m_PseudoStates; //Field offset: 0xA4
	[CompilerGenerated]
	private int <containedPointerIds>k__BackingField; //Field offset: 0xA8
	private LayoutNode m_LayoutNode; //Field offset: 0xB0
	private readonly VisualElementTransformData* m_TransformDataPTr; //Field offset: 0xF0
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StyleVariableContext variableContext; //Field offset: 0xF8
	internal int inheritedStylesHash; //Field offset: 0x100
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal readonly uint controlid; //Field offset: 0x104
	internal int imguiContainerDescendantCount; //Field offset: 0x108
	private bool m_EnabledSelf; //Field offset: 0x10C
	private LanguageDirection m_LanguageDirection; //Field offset: 0x110
	private LanguageDirection m_LocalLanguageDirection; //Field offset: 0x114
	[CompilerGenerated]
	private Action<MeshGenerationContext> <generateVisualContent>k__BackingField; //Field offset: 0x118
	private List<IValueAnimationUpdate> m_RunningAnimations; //Field offset: 0x120
	private object m_DataSource; //Field offset: 0x128
	private PathRef m_DataSourcePath; //Field offset: 0x130
	private readonly int m_TrickleDownHandleEventCategories; //Field offset: 0x138
	private readonly int m_BubbleUpHandleEventCategories; //Field offset: 0x13C
	private int m_BubbleUpEventCallbackCategories; //Field offset: 0x140
	private int m_TrickleDownEventCallbackCategories; //Field offset: 0x144
	private int m_EventInterestSelfCategories; //Field offset: 0x148
	private int m_CachedEventInterestParentCategories; //Field offset: 0x14C
	private uint m_NextParentCachedVersion; //Field offset: 0x150
	private uint m_NextParentRequiredVersion; //Field offset: 0x154
	private VisualElement m_CachedNextParentWithEventInterests; //Field offset: 0x158
	[CompilerGenerated]
	private readonly Hierarchy <hierarchy>k__BackingField; //Field offset: 0x160
	private VisualElement m_PhysicalParent; //Field offset: 0x168
	private VisualElement m_LogicalParent; //Field offset: 0x170
	private List<VisualElement> m_Children; //Field offset: 0x178
	[CompilerGenerated]
	private BaseVisualElementPanel <elementPanel>k__BackingField; //Field offset: 0x180
	private VisualTreeAsset m_VisualTreeAssetSource; //Field offset: 0x188
	internal InlineStyleAccess inlineStyleAccess; //Field offset: 0x190
	internal ResolvedStyleAccess resolvedStyleAccess; //Field offset: 0x198
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal List<StyleSheet> styleSheetList; //Field offset: 0x1A0
	private readonly TypeData m_TypeData; //Field offset: 0x1A8

	internal bool areAncestorsAndSelfDisplayed
	{
		 get { } //Length: 16
		 set { } //Length: 96
	}

	internal Rect boundingBox
	{
		 get { } //Length: 136
	}

	internal bool boundingBoxDirtiedSinceLastLayoutPass
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	private Rect boundingBoxInParentSpace
	{
		 get { } //Length: 64
	}

	internal Rect boundingBoxWithoutNested
	{
		 get { } //Length: 148
	}

	public override bool canGrabFocus
	{
		 get { } //Length: 284
	}

	[CreateProperty(ReadOnly = True)]
	public int childCount
	{
		 get { } //Length: 104
	}

	internal List<string> classList
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 188
	}

	internal ComputedStyle computedStyle
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 12
	}

	internal int containedPointerIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual VisualElement contentContainer
	{
		 get { } //Length: 4
	}

	[CreateProperty(ReadOnly = True)]
	public Rect contentRect
	{
		 get { } //Length: 592
	}

	public ICustomStyle customStyle
	{
		 get { } //Length: 4
	}

	internal CustomStyleAccess customStyleAccess
	{
		 get { } //Length: 44
	}

	[CreateProperty]
	public object dataSource
	{
		 get { } //Length: 8
		 set { } //Length: 204
	}

	[CreateProperty]
	public PropertyPath dataSourcePath
	{
		 get { } //Length: 64
		 set { } //Length: 352
	}

	internal bool disableClipping
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	[CreateProperty]
	public bool disablePlayModeTint
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	internal bool disableRendering
	{
		 get { } //Length: 12
		 set { } //Length: 76
	}

	internal BaseVisualElementPanel elementPanel
	{
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.GraphToolkitModule"})]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty(ReadOnly = True)]
	public bool enabledInHierarchy
	{
		 get { } //Length: 16
	}

	[CreateProperty]
	public bool enabledSelf
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	internal bool enableViewDataPersistence
	{
		 get { } //Length: 12
	}

	internal int eventInterestParentCategories
	{
		 get { } //Length: 64
	}

	internal VisualElementFlags flags
	{
		 get { } //Length: 52
		 set { } //Length: 188
	}

	public override FocusController focusController
	{
		 get { } //Length: 176
	}

	internal string fullTypeName
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 24
	}

	public Action<MeshGenerationContext> generateVisualContent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private bool has3DRotation
	{
		 get { } //Length: 268
	}

	internal bool has3DTransform
	{
		 get { } //Length: 80
	}

	private bool has3DTranslation
	{
		 get { } //Length: 56
	}

	internal bool hasCompletedAnimations
	{
		 get { } //Length: 172
	}

	internal bool hasDefaultRotationAndScale
	{
		 get { } //Length: 288
	}

	internal bool hasInlineStyle
	{
		 get { } //Length: 16
	}

	internal bool hasOneOrMorePointerCaptures
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool hasRunningAnimations
	{
		 get { } //Length: 172
	}

	internal bool hasSize
	{
		 get { } //Length: 196
	}

	public Hierarchy hierarchy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal bool isBoundingBoxDirty
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	internal bool isBoundingBoxWithoutNestedDirty
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	internal bool isCompositeRoot
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isDataSourcePathEmpty
	{
		 get { } //Length: 24
	}

	internal bool isEventInterestParentCategoriesDirty
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isLocalBounds3DDirty
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	internal bool isLocalBoundsWithoutNested3DDirty
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	private bool isParentEnabledInHierarchy
	{
		 get { } //Length: 48
	}

	internal bool isRootVisualContainer
	{
		 get { } //Length: 64
	}

	internal bool isWorldSpaceRootPanelComponent
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isWorldTransformDirty
	{
		 get { } //Length: 16
	}

	internal bool isWorldTransformInverseDirty
	{
		 set { } //Length: 36
	}

	internal bool isWorldTransformInverseOrDependenciesDirty
	{
		 get { } //Length: 20
	}

	public VisualElement Item
	{
		 get { } //Length: 116
	}

	[CreateProperty]
	public LanguageDirection languageDirection
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	[CreateProperty(ReadOnly = True)]
	public Rect layout
	{
		 get { } //Length: 172
	}

	internal LayoutNode layoutNode
	{
		 get { } //Length: 8
	}

	internal Vector2 layoutPosition
	{
		 get { } //Length: 144
	}

	internal Vector2 layoutSize
	{
		 get { } //Length: 144
	}

	[CreateProperty(ReadOnly = True)]
	public Rect localBound
	{
		 get { } //Length: 180
	}

	internal Bounds localBounds3D
	{
		 get { } //Length: 288
	}

	internal Bounds localBounds3DWithoutNested3D
	{
		 get { } //Length: 288
	}

	internal Bounds localBoundsPicking3D
	{
		 get { } //Length: 288
	}

	internal LanguageDirection localLanguageDirection
	{
		 get { } //Length: 8
		 set { } //Length: 240
	}

	[CreateProperty]
	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	internal bool needs3DBounds
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	internal VisualElement nextParentWithEventInterests
	{
		 get { } //Length: 212
	}

	protected Rect paddingRect
	{
		 get { } //Length: 728
	}

	[CreateProperty(ReadOnly = True)]
	public IPanel panel
	{
		 get { } //Length: 8
	}

	public VisualElement parent
	{
		 get { } //Length: 8
	}

	[CreateProperty]
	public PickingMode pickingMode
	{
		 get { } //Length: 16
		 set { } //Length: 184
	}

	internal Color playModeTintColor
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
		 get { } //Length: 60
	}

	private Vector3 positionWithLayout
	{
		 get { } //Length: 192
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal PseudoStates pseudoStates
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	internal bool receivesHierarchyGeometryChangedEvents
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal Rect rect
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 152
	}

	internal RenderHints renderHints
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	internal bool requireMeasureFunction
	{
		 get { } //Length: 12
		 set { } //Length: 160
	}

	[CreateProperty]
	public IResolvedStyle resolvedStyle
	{
		 get { } //Length: 128
	}

	public bool resourcesReleased
	{
		 get { } //Length: 56
	}

	public float scaledPixelsPerPoint
	{
		 get { } //Length: 140
	}

	[Obsolete("scaledPixelsPerPoint_noChecks is deprecated. Use scaledPixelsPerPoint instead.")]
	internal float scaledPixelsPerPoint_noChecks
	{
		 get { } //Length: 20
	}

	public IVisualElementScheduler schedule
	{
		 get { } //Length: 4
	}

	[CreateProperty]
	public IStyle style
	{
		 get { } //Length: 116
	}

	internal IStylePropertyAnimations styleAnimation
	{
		 get { } //Length: 4
	}

	internal bool styleInitialized
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	[CreateProperty(ReadOnly = True)]
	public VisualElementStyleSheetSet styleSheets
	{
		 get { } //Length: 28
	}

	[CreateProperty]
	public string tooltip
	{
		 get { } //Length: 136
		 set { } //Length: 396
	}

	private VisualElementTransformData transformData
	{
		 get { } //Length: 8
	}

	internal VisualElementTransformFlags transformFlags
	{
		 get { } //Length: 12
	}

	private TypeData typeData
	{
		 get { } //Length: 8
	}

	internal string typeName
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 24
	}

	private Align UnityEngine.UIElements.IResolvedStyle.alignContent
	{
		 get { } //Length: 168
	}

	private Align UnityEngine.UIElements.IResolvedStyle.alignItems
	{
		 get { } //Length: 172
	}

	private Align UnityEngine.UIElements.IResolvedStyle.alignSelf
	{
		 get { } //Length: 172
	}

	private Ratio UnityEngine.UIElements.IResolvedStyle.aspectRatio
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.backgroundColor
	{
		 get { } //Length: 172
	}

	private Background UnityEngine.UIElements.IResolvedStyle.backgroundImage
	{
		 get { } //Length: 200
	}

	private BackgroundPosition UnityEngine.UIElements.IResolvedStyle.backgroundPositionX
	{
		 get { } //Length: 180
	}

	private BackgroundPosition UnityEngine.UIElements.IResolvedStyle.backgroundPositionY
	{
		 get { } //Length: 180
	}

	private BackgroundRepeat UnityEngine.UIElements.IResolvedStyle.backgroundRepeat
	{
		 get { } //Length: 172
	}

	private BackgroundSize UnityEngine.UIElements.IResolvedStyle.backgroundSize
	{
		 get { } //Length: 208
	}

	private Color UnityEngine.UIElements.IResolvedStyle.borderBottomColor
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderBottomLeftRadius
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderBottomRightRadius
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderBottomWidth
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.borderLeftColor
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderLeftWidth
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.borderRightColor
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderRightWidth
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.borderTopColor
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderTopLeftRadius
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderTopRightRadius
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.borderTopWidth
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.bottom
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.color
	{
		 get { } //Length: 172
	}

	private DisplayStyle UnityEngine.UIElements.IResolvedStyle.display
	{
		 get { } //Length: 172
	}

	private IEnumerable<FilterFunction> UnityEngine.UIElements.IResolvedStyle.filter
	{
		 get { } //Length: 172
	}

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.flexBasis
	{
		 get { } //Length: 172
	}

	private FlexDirection UnityEngine.UIElements.IResolvedStyle.flexDirection
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.flexGrow
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.flexShrink
	{
		 get { } //Length: 172
	}

	private Wrap UnityEngine.UIElements.IResolvedStyle.flexWrap
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.fontSize
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.height
	{
		 get { } //Length: 172
	}

	private Justify UnityEngine.UIElements.IResolvedStyle.justifyContent
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.left
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.letterSpacing
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.marginBottom
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.marginLeft
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.marginRight
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.marginTop
	{
		 get { } //Length: 172
	}

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.maxHeight
	{
		 get { } //Length: 172
	}

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.maxWidth
	{
		 get { } //Length: 172
	}

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.minHeight
	{
		 get { } //Length: 172
	}

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.minWidth
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.opacity
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.paddingBottom
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.paddingLeft
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.paddingRight
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.paddingTop
	{
		 get { } //Length: 172
	}

	private Position UnityEngine.UIElements.IResolvedStyle.position
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.right
	{
		 get { } //Length: 172
	}

	private Rotate UnityEngine.UIElements.IResolvedStyle.rotate
	{
		 get { } //Length: 208
	}

	private Scale UnityEngine.UIElements.IResolvedStyle.scale
	{
		 get { } //Length: 172
	}

	private TextOverflow UnityEngine.UIElements.IResolvedStyle.textOverflow
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.top
	{
		 get { } //Length: 172
	}

	private Vector3 UnityEngine.UIElements.IResolvedStyle.transformOrigin
	{
		 get { } //Length: 172
	}

	private IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDelay
	{
		 get { } //Length: 172
	}

	private IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDuration
	{
		 get { } //Length: 172
	}

	private IEnumerable<StylePropertyName> UnityEngine.UIElements.IResolvedStyle.transitionProperty
	{
		 get { } //Length: 172
	}

	private IEnumerable<EasingFunction> UnityEngine.UIElements.IResolvedStyle.transitionTimingFunction
	{
		 get { } //Length: 172
	}

	private Vector3 UnityEngine.UIElements.IResolvedStyle.translate
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.unityBackgroundImageTintColor
	{
		 get { } //Length: 172
	}

	private EditorTextRenderingMode UnityEngine.UIElements.IResolvedStyle.unityEditorTextRenderingMode
	{
		 get { } //Length: 172
	}

	private Font UnityEngine.UIElements.IResolvedStyle.unityFont
	{
		 get { } //Length: 172
	}

	private FontDefinition UnityEngine.UIElements.IResolvedStyle.unityFontDefinition
	{
		 get { } //Length: 172
	}

	private FontStyle UnityEngine.UIElements.IResolvedStyle.unityFontStyleAndWeight
	{
		 get { } //Length: 172
	}

	private MaterialDefinition UnityEngine.UIElements.IResolvedStyle.unityMaterial
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.unityParagraphSpacing
	{
		 get { } //Length: 172
	}

	private int UnityEngine.UIElements.IResolvedStyle.unitySliceBottom
	{
		 get { } //Length: 172
	}

	private int UnityEngine.UIElements.IResolvedStyle.unitySliceLeft
	{
		 get { } //Length: 172
	}

	private int UnityEngine.UIElements.IResolvedStyle.unitySliceRight
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.unitySliceScale
	{
		 get { } //Length: 172
	}

	private int UnityEngine.UIElements.IResolvedStyle.unitySliceTop
	{
		 get { } //Length: 172
	}

	private SliceType UnityEngine.UIElements.IResolvedStyle.unitySliceType
	{
		 get { } //Length: 172
	}

	private TextAnchor UnityEngine.UIElements.IResolvedStyle.unityTextAlign
	{
		 get { } //Length: 172
	}

	private TextGeneratorType UnityEngine.UIElements.IResolvedStyle.unityTextGenerator
	{
		 get { } //Length: 172
	}

	private Color UnityEngine.UIElements.IResolvedStyle.unityTextOutlineColor
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.unityTextOutlineWidth
	{
		 get { } //Length: 172
	}

	private TextOverflowPosition UnityEngine.UIElements.IResolvedStyle.unityTextOverflowPosition
	{
		 get { } //Length: 172
	}

	private Visibility UnityEngine.UIElements.IResolvedStyle.visibility
	{
		 get { } //Length: 172
	}

	private WhiteSpace UnityEngine.UIElements.IResolvedStyle.whiteSpace
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.width
	{
		 get { } //Length: 172
	}

	private float UnityEngine.UIElements.IResolvedStyle.wordSpacing
	{
		 get { } //Length: 172
	}

	private int UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private int UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty]
	public UsageHints usageHints
	{
		 get { } //Length: 24
		 set { } //Length: 232
	}

	[CreateProperty]
	public object userData
	{
		 get { } //Length: 160
		 set { } //Length: 200
	}

	internal bool useRenderTexture
	{
		 get { } //Length: 464
	}

	internal bool usesContainsPoint
	{
		 set { } //Length: 36
	}

	[CreateProperty]
	public string viewDataKey
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	[CreateProperty]
	public bool visible
	{
		 get { } //Length: 184
		 set { } //Length: 340
	}

	[CreateProperty(ReadOnly = True)]
	public VisualTreeAsset visualTreeAssetSource
	{
		 get { } //Length: 8
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 16
	}

	[CreateProperty(ReadOnly = True)]
	public Rect worldBound
	{
		 get { } //Length: 304
	}

	internal Rect worldClip
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 164
	}

	[CreateProperty(ReadOnly = True)]
	public Matrix4x4 worldTransform
	{
		 get { } //Length: 132
	}

	internal Matrix4x4 worldTransformInverse
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
		 get { } //Length: 76
	}

	internal Matrix4x4 worldTransformRef
	{
		 get { } //Length: 112
	}

	private static VisualElement() { }

	public VisualElement() { }

	[CompilerGenerated]
	internal static bool <CalculateConservativeBounds>g__IsNaN|792_0(Vector3 v) { }

	internal void Add(VisualElement child, bool ignoreContentContainer) { }

	public void Add(VisualElement child) { }

	internal void AddEventCallbackCategories(int eventCategories, CallbackOptions callbackOptions) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal void AddStyleSheetPath(string sheetPath) { }

	public void AddToClassList(string className) { }

	private void AssignMeasureFunction() { }

	private void AttachDataSource() { }

	internal static Bounds CalculateConservativeBounds(ref Matrix4x4 matrix, Bounds bounds) { }

	internal static Rect CalculateConservativeRect(ref Matrix4x4 matrix, Rect rect) { }

	private void ChangeIMGUIContainerCount(int delta) { }

	private static void CheckUserKeyArgument(PropertyName key) { }

	internal int ChildCount(bool ignoreContentContainer) { }

	public IEnumerable<VisualElement> Children() { }

	public bool ClassListContains(string cls) { }

	public void Clear() { }

	public void Clear(VisualElementClearOptions options) { }

	public bool Contains(VisualElement child) { }

	public virtual bool ContainsPoint(Vector2 localPoint) { }

	private void CreateBindingRequests() { }

	private void DetachDataSource() { }

	private void DirtyNextParentWithEventInterests() { }

	protected internal virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	public void EnableInClassList(string className, bool enable) { }

	internal void EnsureWorldTransformAndClipUpToDate() { }

	protected override void Finalize() { }

	private void FinalizeLayout(VersionChangeType changes) { }

	public VisualElement FindCommonAncestor(VisualElement other) { }

	public sealed override void Focus() { }

	private void GatherAllChildren(List<VisualElement> elements) { }

	internal bool get_areAncestorsAndSelfDisplayed() { }

	internal Rect get_boundingBox() { }

	internal bool get_boundingBoxDirtiedSinceLastLayoutPass() { }

	private Rect get_boundingBoxInParentSpace() { }

	internal Rect get_boundingBoxWithoutNested() { }

	public override bool get_canGrabFocus() { }

	public int get_childCount() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal List<string> get_classList() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ComputedStyle get_computedStyle() { }

	[CompilerGenerated]
	internal int get_containedPointerIds() { }

	public virtual VisualElement get_contentContainer() { }

	public Rect get_contentRect() { }

	public ICustomStyle get_customStyle() { }

	internal CustomStyleAccess get_customStyleAccess() { }

	public object get_dataSource() { }

	public PropertyPath get_dataSourcePath() { }

	internal bool get_disableClipping() { }

	public bool get_disablePlayModeTint() { }

	internal bool get_disableRendering() { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.GraphToolkitModule"})]
	internal BaseVisualElementPanel get_elementPanel() { }

	public bool get_enabledInHierarchy() { }

	public bool get_enabledSelf() { }

	internal bool get_enableViewDataPersistence() { }

	internal int get_eventInterestParentCategories() { }

	internal VisualElementFlags get_flags() { }

	public override FocusController get_focusController() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal string get_fullTypeName() { }

	[CompilerGenerated]
	public Action<MeshGenerationContext> get_generateVisualContent() { }

	private bool get_has3DRotation() { }

	internal bool get_has3DTransform() { }

	private bool get_has3DTranslation() { }

	internal bool get_hasCompletedAnimations() { }

	internal bool get_hasDefaultRotationAndScale() { }

	internal bool get_hasInlineStyle() { }

	internal bool get_hasOneOrMorePointerCaptures() { }

	internal bool get_hasRunningAnimations() { }

	internal bool get_hasSize() { }

	[CompilerGenerated]
	public Hierarchy get_hierarchy() { }

	internal bool get_isBoundingBoxDirty() { }

	internal bool get_isBoundingBoxWithoutNestedDirty() { }

	internal bool get_isCompositeRoot() { }

	internal bool get_isDataSourcePathEmpty() { }

	internal bool get_isEventInterestParentCategoriesDirty() { }

	internal bool get_isLocalBounds3DDirty() { }

	internal bool get_isLocalBoundsWithoutNested3DDirty() { }

	private bool get_isParentEnabledInHierarchy() { }

	internal bool get_isRootVisualContainer() { }

	internal bool get_isWorldSpaceRootPanelComponent() { }

	internal bool get_isWorldTransformDirty() { }

	internal bool get_isWorldTransformInverseOrDependenciesDirty() { }

	public VisualElement get_Item(int key) { }

	public LanguageDirection get_languageDirection() { }

	public Rect get_layout() { }

	internal LayoutNode get_layoutNode() { }

	internal Vector2 get_layoutPosition() { }

	internal Vector2 get_layoutSize() { }

	public Rect get_localBound() { }

	internal Bounds get_localBounds3D() { }

	internal Bounds get_localBounds3DWithoutNested3D() { }

	internal Bounds get_localBoundsPicking3D() { }

	internal LanguageDirection get_localLanguageDirection() { }

	public string get_name() { }

	internal bool get_needs3DBounds() { }

	internal VisualElement get_nextParentWithEventInterests() { }

	protected Rect get_paddingRect() { }

	public IPanel get_panel() { }

	public VisualElement get_parent() { }

	public PickingMode get_pickingMode() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal Color get_playModeTintColor() { }

	private Vector3 get_positionWithLayout() { }

	internal PseudoStates get_pseudoStates() { }

	internal bool get_receivesHierarchyGeometryChangedEvents() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Rect get_rect() { }

	internal RenderHints get_renderHints() { }

	internal bool get_requireMeasureFunction() { }

	public IResolvedStyle get_resolvedStyle() { }

	public bool get_resourcesReleased() { }

	public float get_scaledPixelsPerPoint() { }

	internal float get_scaledPixelsPerPoint_noChecks() { }

	public IVisualElementScheduler get_schedule() { }

	public IStyle get_style() { }

	internal IStylePropertyAnimations get_styleAnimation() { }

	internal bool get_styleInitialized() { }

	public VisualElementStyleSheetSet get_styleSheets() { }

	public string get_tooltip() { }

	private VisualElementTransformData get_transformData() { }

	internal VisualElementTransformFlags get_transformFlags() { }

	private TypeData get_typeData() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal string get_typeName() { }

	public UsageHints get_usageHints() { }

	public object get_userData() { }

	internal bool get_useRenderTexture() { }

	public string get_viewDataKey() { }

	public bool get_visible() { }

	public VisualTreeAsset get_visualTreeAssetSource() { }

	public Rect get_worldBound() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Rect get_worldClip() { }

	public Matrix4x4 get_worldTransform() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	internal Matrix4x4 get_worldTransformInverse() { }

	internal Matrix4x4 get_worldTransformRef() { }

	private VisualElementAnimationSystem GetAnimationSystem() { }

	internal bool GetCachedNextParentWithEventInterests(out VisualElement nextParent) { }

	internal List<string> GetClassesForIteration() { }

	public T GetFirstAncestorOfType() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule", "UnityEditor.GraphToolkitModule"})]
	internal VisualElement GetFirstAncestorWhere(Predicate<VisualElement> predicate) { }

	public T GetFirstOfType() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal string GetFullHierarchicalViewDataKey() { }

	internal void GetFullHierarchicalViewDataKey(StringBuilder key) { }

	internal VisualElement GetNextElementDepthFirst() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static TypeData GetOrCreateTypeData(Type t) { }

	private Nullable<float> GetParentSizeForLengthConversion(StylePropertyId id, int subPropertyIndex = null) { }

	internal void GetPivotedMatrixWithLayout(out Matrix4x4 result) { }

	internal VisualElement GetPreviousElementDepthFirst() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal object GetProperty(PropertyName key) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement GetRootVisualContainer(bool stopAtNearestRoot = null) { }

	private IStylePropertyAnimationSystem GetStylePropertyAnimationSystem() { }

	internal bool HasBubbleUpEventCallbacks(int eventCategories) { }

	internal bool HasBubbleUpEventInterests(int eventCategories) { }

	internal bool HasBubbleUpHandleEvent(int eventCategories) { }

	private void HasChangedPanel(BaseVisualElementPanel prevPanel) { }

	internal bool HasParentEventInterests(EventCategory eventCategory) { }

	internal bool HasParentEventInterests(int eventCategories) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal bool HasProperty(PropertyName key) { }

	internal bool HasSelfEventInterests(EventCategory eventCategory) { }

	internal bool HasSelfEventInterests(int eventCategories) { }

	internal bool HasTrickleDownEventCallbacks(int eventCategories) { }

	internal bool HasTrickleDownEventInterests(int eventCategories) { }

	internal bool HasTrickleDownHandleEvent(int eventCategories) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void IncrementVersion(VersionChangeType changeType) { }

	internal void Insert(int index, VisualElement element, bool ignoreContentContainer) { }

	public void Insert(int index, VisualElement element) { }

	internal void InvokeGenerateVisualContent(MeshGenerationContext mgc) { }

	internal void InvokeHierarchyChanged(HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	private static bool IsPartOfCapturedChain(VisualElement self, in IEventHandler capturingElement) { }

	public void MarkDirtyRepaint() { }

	internal void MarkRenderHintsClean() { }

	internal static float Max(float a, float b, float c, float d) { }

	internal static void Measure(VisualElement ve, ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, out LayoutSize result) { }

	internal static float Min(float a, float b, float c, float d) { }

	internal static void MultiplyMatrix34(ref Matrix4x4 lhs, ref Matrix4x4 rhs, out Matrix4x4 res) { }

	internal static Vector2 MultiplyMatrix44Point2(ref Matrix4x4 lhs, Vector2 point) { }

	internal static Vector3 MultiplyMatrix44Point2ToPoint3(ref Matrix4x4 lhs, Vector2 point) { }

	internal static Vector2 MultiplyMatrix44Point3ToPoint2(ref Matrix4x4 lhs, Vector3 point) { }

	internal static Vector2 MultiplyVector2(ref Matrix4x4 lhs, Vector2 vector) { }

	internal virtual void OnChildAdded(VisualElement child) { }

	internal virtual void OnChildRemoved(VisualElement child) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal virtual void OnViewDataReady() { }

	internal static void OrderMinMaxBounds(ref Bounds bounds) { }

	internal static void OrderMinMaxRect(ref Rect rect) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void OverwriteFromViewData(object obj, string key) { }

	private void ProcessBindingRequests() { }

	private void PropagateCachedNextParentWithEventInterests(VisualElement nextParent, VisualElement stopParent) { }

	private void PropagateEnabledToChildren(bool value) { }

	internal void RegisterAnimation(IValueAnimationUpdate anim) { }

	private void RegisterRunningAnimations() { }

	public void ReleaseResources() { }

	internal void ReleaseResourcesNoChecks() { }

	public void RemoveFromClassList(string className) { }

	public void RemoveFromHierarchy() { }

	private void RemoveMeasureFunction() { }

	internal StyleFloat ResolveLengthValue(Length length, bool isRow) { }

	private Quaternion ResolveRotation() { }

	private Vector3 ResolveScale() { }

	internal Vector3 ResolveTransformOrigin() { }

	internal Vector3 ResolveTranslate() { }

	internal VisualElement RetargetElement(VisualElement retargetAgainst) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void SaveViewData() { }

	internal sealed override void SendEvent(EventBase e, DispatchMode dispatchMode) { }

	public sealed override void SendEvent(EventBase e) { }

	internal void set_areAncestorsAndSelfDisplayed(bool value) { }

	internal void set_boundingBoxDirtiedSinceLastLayoutPass(bool value) { }

	[CompilerGenerated]
	internal void set_containedPointerIds(int value) { }

	public void set_dataSource(object value) { }

	public void set_dataSourcePath(PropertyPath value) { }

	internal void set_disableClipping(bool value) { }

	public void set_disablePlayModeTint(bool value) { }

	internal void set_disableRendering(bool value) { }

	[CompilerGenerated]
	private void set_elementPanel(BaseVisualElementPanel value) { }

	public void set_enabledSelf(bool value) { }

	internal void set_flags(VisualElementFlags value) { }

	[CompilerGenerated]
	public void set_generateVisualContent(Action<MeshGenerationContext> value) { }

	internal void set_hasOneOrMorePointerCaptures(bool value) { }

	internal void set_isBoundingBoxDirty(bool value) { }

	internal void set_isBoundingBoxWithoutNestedDirty(bool value) { }

	internal void set_isCompositeRoot(bool value) { }

	internal void set_isEventInterestParentCategoriesDirty(bool value) { }

	internal void set_isLocalBounds3DDirty(bool value) { }

	internal void set_isLocalBoundsWithoutNested3DDirty(bool value) { }

	internal void set_isWorldSpaceRootPanelComponent(bool value) { }

	internal void set_isWorldTransformInverseDirty(bool value) { }

	public void set_languageDirection(LanguageDirection value) { }

	internal void set_localLanguageDirection(LanguageDirection value) { }

	public void set_name(string value) { }

	internal void set_needs3DBounds(bool value) { }

	public void set_pickingMode(PickingMode value) { }

	internal void set_pseudoStates(PseudoStates value) { }

	internal void set_receivesHierarchyGeometryChangedEvents(bool value) { }

	internal void set_renderHints(RenderHints value) { }

	internal void set_requireMeasureFunction(bool value) { }

	internal void set_styleInitialized(bool value) { }

	public void set_tooltip(string value) { }

	public void set_usageHints(UsageHints value) { }

	public void set_userData(object value) { }

	internal void set_usesContainsPoint(bool value) { }

	public void set_viewDataKey(string value) { }

	public void set_visible(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_visualTreeAssetSource(VisualTreeAsset value) { }

	public void SetActivePseudoState(bool value) { }

	internal void SetAsNextParentWithEventInterests() { }

	internal void SetComputedStyle(ref ComputedStyle newStyle) { }

	public void SetEnabled(bool value) { }

	private bool SetEnabledFromHierarchyPrivate(bool state) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void SetInlineRule(StyleSheet sheet, StyleRule rule, StyleVariableContext variableContext = null) { }

	internal void SetPanel(BaseVisualElementPanel p) { }

	internal void SetPanelBatched(BaseVisualElementPanel p, List<VisualElement> elements) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal void SetProperty(PropertyName key, object value) { }

	private void SetPropertyInternal(PropertyName key, object value) { }

	internal void SetTooltip(TooltipEvent e) { }

	internal bool ShouldClip() { }

	internal long TimeSinceStartupMs() { }

	public override string ToString() { }

	private void TrackSource(object previous, object current) { }

	internal static void TransformAlignedBounds(ref Matrix4x4 matrix, ref Bounds bounds) { }

	internal void TransformAlignedBoundsToParentSpace(ref Bounds bounds) { }

	internal static void TransformAlignedRect(ref Matrix4x4 matrix, ref Rect rect) { }

	private void TransformAlignedRectToParentSpace(ref Rect rect) { }

	private static void TranslateMatrix34InPlace(ref Matrix4x4 lhs, Vector3 rhs) { }

	internal bool TryConvertBackgroundSizeUnits(ref BackgroundSize from, ref BackgroundSize to) { }

	internal bool TryConvertLengthUnits(StylePropertyId id, ref Length from, ref Length to, int subPropertyIndex = null) { }

	internal bool TryConvertTransformOriginUnits(ref TransformOrigin from, ref TransformOrigin to) { }

	internal bool TryConvertTranslateUnits(ref Translate from, ref Translate to) { }

	public bool TryGetBinding(BindingId bindingId, out Binding binding) { }

	private bool UnityEngine.UIElements.ICustomStyle.TryGetValue(CustomStyleProperty<Color> property, out Color value) { }

	private bool UnityEngine.UIElements.ICustomStyle.TryGetValue(CustomStyleProperty<float> property, out float value) { }

	private Align UnityEngine.UIElements.IResolvedStyle.get_alignContent() { }

	private Align UnityEngine.UIElements.IResolvedStyle.get_alignItems() { }

	private Align UnityEngine.UIElements.IResolvedStyle.get_alignSelf() { }

	private Ratio UnityEngine.UIElements.IResolvedStyle.get_aspectRatio() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_backgroundColor() { }

	private Background UnityEngine.UIElements.IResolvedStyle.get_backgroundImage() { }

	private BackgroundPosition UnityEngine.UIElements.IResolvedStyle.get_backgroundPositionX() { }

	private BackgroundPosition UnityEngine.UIElements.IResolvedStyle.get_backgroundPositionY() { }

	private BackgroundRepeat UnityEngine.UIElements.IResolvedStyle.get_backgroundRepeat() { }

	private BackgroundSize UnityEngine.UIElements.IResolvedStyle.get_backgroundSize() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_borderBottomColor() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderBottomLeftRadius() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderBottomRightRadius() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderBottomWidth() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_borderLeftColor() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderLeftWidth() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_borderRightColor() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderRightWidth() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_borderTopColor() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderTopLeftRadius() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderTopRightRadius() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_borderTopWidth() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_bottom() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_color() { }

	private DisplayStyle UnityEngine.UIElements.IResolvedStyle.get_display() { }

	private IEnumerable<FilterFunction> UnityEngine.UIElements.IResolvedStyle.get_filter() { }

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.get_flexBasis() { }

	private FlexDirection UnityEngine.UIElements.IResolvedStyle.get_flexDirection() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_flexGrow() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_flexShrink() { }

	private Wrap UnityEngine.UIElements.IResolvedStyle.get_flexWrap() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_fontSize() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_height() { }

	private Justify UnityEngine.UIElements.IResolvedStyle.get_justifyContent() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_left() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_letterSpacing() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_marginBottom() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_marginLeft() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_marginRight() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_marginTop() { }

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.get_maxHeight() { }

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.get_maxWidth() { }

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.get_minHeight() { }

	private StyleFloat UnityEngine.UIElements.IResolvedStyle.get_minWidth() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_opacity() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_paddingBottom() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_paddingLeft() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_paddingRight() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_paddingTop() { }

	private Position UnityEngine.UIElements.IResolvedStyle.get_position() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_right() { }

	private Rotate UnityEngine.UIElements.IResolvedStyle.get_rotate() { }

	private Scale UnityEngine.UIElements.IResolvedStyle.get_scale() { }

	private TextOverflow UnityEngine.UIElements.IResolvedStyle.get_textOverflow() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_top() { }

	private Vector3 UnityEngine.UIElements.IResolvedStyle.get_transformOrigin() { }

	private IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.get_transitionDelay() { }

	private IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.get_transitionDuration() { }

	private IEnumerable<StylePropertyName> UnityEngine.UIElements.IResolvedStyle.get_transitionProperty() { }

	private IEnumerable<EasingFunction> UnityEngine.UIElements.IResolvedStyle.get_transitionTimingFunction() { }

	private Vector3 UnityEngine.UIElements.IResolvedStyle.get_translate() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_unityBackgroundImageTintColor() { }

	private EditorTextRenderingMode UnityEngine.UIElements.IResolvedStyle.get_unityEditorTextRenderingMode() { }

	private Font UnityEngine.UIElements.IResolvedStyle.get_unityFont() { }

	private FontDefinition UnityEngine.UIElements.IResolvedStyle.get_unityFontDefinition() { }

	private FontStyle UnityEngine.UIElements.IResolvedStyle.get_unityFontStyleAndWeight() { }

	private MaterialDefinition UnityEngine.UIElements.IResolvedStyle.get_unityMaterial() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_unityParagraphSpacing() { }

	private int UnityEngine.UIElements.IResolvedStyle.get_unitySliceBottom() { }

	private int UnityEngine.UIElements.IResolvedStyle.get_unitySliceLeft() { }

	private int UnityEngine.UIElements.IResolvedStyle.get_unitySliceRight() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_unitySliceScale() { }

	private int UnityEngine.UIElements.IResolvedStyle.get_unitySliceTop() { }

	private SliceType UnityEngine.UIElements.IResolvedStyle.get_unitySliceType() { }

	private TextAnchor UnityEngine.UIElements.IResolvedStyle.get_unityTextAlign() { }

	private TextGeneratorType UnityEngine.UIElements.IResolvedStyle.get_unityTextGenerator() { }

	private Color UnityEngine.UIElements.IResolvedStyle.get_unityTextOutlineColor() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_unityTextOutlineWidth() { }

	private TextOverflowPosition UnityEngine.UIElements.IResolvedStyle.get_unityTextOverflowPosition() { }

	private Visibility UnityEngine.UIElements.IResolvedStyle.get_visibility() { }

	private WhiteSpace UnityEngine.UIElements.IResolvedStyle.get_whiteSpace() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_width() { }

	private float UnityEngine.UIElements.IResolvedStyle.get_wordSpacing() { }

	private void UnityEngine.UIElements.IStylePropertyAnimations.CancelAllAnimations() { }

	private void UnityEngine.UIElements.IStylePropertyAnimations.CancelAnimation(StylePropertyId id) { }

	[CompilerGenerated]
	private int UnityEngine.UIElements.IStylePropertyAnimations.get_completedAnimationCount() { }

	[CompilerGenerated]
	private int UnityEngine.UIElements.IStylePropertyAnimations.get_runningAnimationCount() { }

	private void UnityEngine.UIElements.IStylePropertyAnimations.GetAllAnimations(List<StylePropertyId> outPropertyIds) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.IStylePropertyAnimations.set_completedAnimationCount(int value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.IStylePropertyAnimations.set_runningAnimationCount(int value) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, MaterialDefinition from, MaterialDefinition to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, List<FilterFunction> from, List<FilterFunction> to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundSize from, BackgroundSize to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundRepeat from, BackgroundRepeat to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundPosition from, BackgroundPosition to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Ratio from, Ratio to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, EntityId from, EntityId to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool UnityEngine.UIElements.IStylePropertyAnimations.StartEnum(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private void UnityEngine.UIElements.IStylePropertyAnimations.UpdateAnimation(StylePropertyId id) { }

	private IVisualElementScheduledItem UnityEngine.UIElements.IVisualElementScheduler.Execute(Action<TimerState> timerUpdateEvent) { }

	private IVisualElementScheduledItem UnityEngine.UIElements.IVisualElementScheduler.Execute(Action updateEvent) { }

	internal void UnregisterAnimation(IValueAnimationUpdate anim) { }

	private void UnregisterRunningAnimations() { }

	internal void UpdateBoundingBox() { }

	internal void UpdateBoundingBoxWithoutNested() { }

	private void UpdateBounds3D() { }

	internal void UpdateCursorStyle(long eventType) { }

	private void UpdateEventInterestParentCategories() { }

	private void UpdateEventInterestSelfCategories() { }

	internal void UpdateHoverPseudoState() { }

	internal void UpdateHoverPseudoStateAfterCaptureChange(int pointerId) { }

	internal void UpdatePointerCaptureFlag() { }

	internal void UpdateWorldTransform() { }

	internal void UpdateWorldTransformInverse() { }

	internal void UpdateWorldTransformNative() { }

	private void WillChangePanel(BaseVisualElementPanel destinationPanel) { }

}

