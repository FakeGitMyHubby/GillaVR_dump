namespace UnityEngine.UIElements;

public class ScrollView : VisualElement
{
	public enum NestedInteractionKind : int
	{
		Default = null,
		StopScrolling = null,
		ForwardScrolling = null,
	}

	public enum TouchScrollBehavior : int
	{
		Unrestricted = null,
		Elastic = null,
		Clamped = null,
	}

	internal enum TouchScrollingResult : int
	{
		Apply = null,
		Forward = null,
		Block = null,
	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectTraits`1
	{

		public UxmlObjectTraits`1() { }

	}

	internal static readonly BindingId horizontalScrollerVisibilityProperty; //Field offset: 0x0
	internal static readonly BindingId verticalScrollerVisibilityProperty; //Field offset: 0x98
	internal static readonly BindingId scrollOffsetProperty; //Field offset: 0x130
	internal static readonly BindingId horizontalPageSizeProperty; //Field offset: 0x1C8
	internal static readonly BindingId verticalPageSizeProperty; //Field offset: 0x260
	internal static readonly BindingId mouseWheelScrollSizeProperty; //Field offset: 0x2F8
	internal static readonly BindingId scrollDecelerationRateProperty; //Field offset: 0x390
	internal static readonly BindingId elasticityProperty; //Field offset: 0x428
	internal static readonly BindingId touchScrollBehaviorProperty; //Field offset: 0x4C0
	internal static readonly BindingId nestedInteractionKindProperty; //Field offset: 0x558
	internal static readonly BindingId modeProperty; //Field offset: 0x5F0
	internal static readonly BindingId elasticAnimationIntervalMsProperty; //Field offset: 0x688
	private static readonly float k_DefaultScrollDecelerationRate; //Field offset: 0x720
	private static readonly float k_DefaultElasticity; //Field offset: 0x724
	public static readonly string ussClassName; //Field offset: 0x728
	public static readonly string viewportUssClassName; //Field offset: 0x730
	public static readonly string horizontalVariantViewportUssClassName; //Field offset: 0x738
	public static readonly string verticalVariantViewportUssClassName; //Field offset: 0x740
	public static readonly string verticalHorizontalVariantViewportUssClassName; //Field offset: 0x748
	public static readonly string contentAndVerticalScrollUssClassName; //Field offset: 0x750
	public static readonly string contentUssClassName; //Field offset: 0x758
	public static readonly string horizontalVariantContentUssClassName; //Field offset: 0x760
	public static readonly string verticalVariantContentUssClassName; //Field offset: 0x768
	public static readonly string verticalHorizontalVariantContentUssClassName; //Field offset: 0x770
	public static readonly string hScrollerUssClassName; //Field offset: 0x778
	public static readonly string vScrollerUssClassName; //Field offset: 0x780
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x788
	public static readonly string verticalVariantUssClassName; //Field offset: 0x790
	public static readonly string verticalHorizontalVariantUssClassName; //Field offset: 0x798
	public static readonly string scrollVariantUssClassName; //Field offset: 0x7A0
	private VisualElement m_DeferredScrollToElement; //Field offset: 0x1B0
	private IVisualElementScheduledItem m_DeferredScrollTo; //Field offset: 0x1B8
	private Vector2 m_LastDeferredScrollOffset; //Field offset: 0x1C0
	private int m_DeferredScrollToAttempts; //Field offset: 0x1C8
	private int m_FirstLayoutPass; //Field offset: 0x1CC
	private ScrollerVisibility m_HorizontalScrollerVisibility; //Field offset: 0x1D0
	private ScrollerVisibility m_VerticalScrollerVisibility; //Field offset: 0x1D4
	private long m_ElasticAnimationIntervalMs; //Field offset: 0x1D8
	private VisualElement m_AttachedRootVisualContainer; //Field offset: 0x1E0
	private float m_SingleLineHeight; //Field offset: 0x1E8
	private bool m_SingleLineHeightDirtyFlag; //Field offset: 0x1EC
	internal bool m_MouseWheelScrollSizeIsInline; //Field offset: 0x1ED
	[DontCreateProperty]
	[SerializeField]
	private Vector2 m_ScrollOffset; //Field offset: 0x1F0
	private float m_HorizontalPageSize; //Field offset: 0x1F8
	private float m_VerticalPageSize; //Field offset: 0x1FC
	private float m_MouseWheelScrollSize; //Field offset: 0x200
	private float m_ScrollDecelerationRate; //Field offset: 0x204
	private float k_ScaledPixelsPerPointMultiplier; //Field offset: 0x208
	private float k_TouchScrollInertiaBaseTimeInterval; //Field offset: 0x20C
	private float m_Elasticity; //Field offset: 0x210
	private TouchScrollBehavior m_TouchScrollBehavior; //Field offset: 0x214
	private NestedInteractionKind m_NestedInteractionKind; //Field offset: 0x218
	[CompilerGenerated]
	private readonly VisualElement <contentViewport>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly Scroller <horizontalScroller>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly Scroller <verticalScroller>k__BackingField; //Field offset: 0x230
	private VisualElement m_ContentContainer; //Field offset: 0x238
	private VisualElement m_ContentAndVerticalScrollContainer; //Field offset: 0x240
	private float previousVerticalTouchScrollTimeStamp; //Field offset: 0x248
	private float previousHorizontalTouchScrollTimeStamp; //Field offset: 0x24C
	private float elapsedTimeSinceLastVerticalTouchScroll; //Field offset: 0x250
	private float elapsedTimeSinceLastHorizontalTouchScroll; //Field offset: 0x254
	private ScrollViewMode m_Mode; //Field offset: 0x258
	private IVisualElementScheduledItem m_ScheduledLayoutPassResetItem; //Field offset: 0x260
	private Vector2 m_StartPosition; //Field offset: 0x268
	private Vector2 m_PointerStartPosition; //Field offset: 0x270
	private Vector2 m_Velocity; //Field offset: 0x278
	private Vector2 m_SpringBackVelocity; //Field offset: 0x280
	private Vector2 m_LowBounds; //Field offset: 0x288
	private Vector2 m_HighBounds; //Field offset: 0x290
	private float m_LastVelocityLerpTime; //Field offset: 0x298
	private int m_TouchDraggingPointerId; //Field offset: 0x29C
	private bool m_StartedMoving; //Field offset: 0x2A0
	private bool m_TouchPointerMoveAllowed; //Field offset: 0x2A1
	private bool m_TouchStoppedVelocity; //Field offset: 0x2A2
	private VisualElement m_CapturedTarget; //Field offset: 0x2A8
	private EventCallback<PointerMoveEvent> m_CapturedTargetPointerMoveCallback; //Field offset: 0x2B0
	private EventCallback<PointerUpEvent> m_CapturedTargetPointerUpCallback; //Field offset: 0x2B8
	internal IVisualElementScheduledItem m_PostPointerUpAnimation; //Field offset: 0x2C0

	public override VisualElement contentContainer
	{
		 get { } //Length: 8
	}

	public VisualElement contentViewport
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CreateProperty]
	public long elasticAnimationIntervalMs
	{
		 get { } //Length: 8
		 set { } //Length: 496
	}

	[CreateProperty]
	public float elasticity
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	private bool hasInertia
	{
		 get { } //Length: 16
	}

	[CreateProperty]
	public float horizontalPageSize
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	public Scroller horizontalScroller
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CreateProperty]
	public ScrollerVisibility horizontalScrollerVisibility
	{
		 get { } //Length: 8
		 set { } //Length: 268
	}

	internal bool isHorizontalScrollDisplayed
	{
		 get { } //Length: 192
	}

	internal bool isVerticalScrollDisplayed
	{
		 get { } //Length: 192
	}

	[CreateProperty]
	public ScrollViewMode mode
	{
		 get { } //Length: 8
		 set { } //Length: 140
	}

	[CreateProperty]
	public float mouseWheelScrollSize
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	internal bool needsHorizontal
	{
		 get { } //Length: 72
	}

	internal bool needsVertical
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 76
	}

	[CreateProperty]
	public NestedInteractionKind nestedInteractionKind
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	internal float scrollableHeight
	{
		 get { } //Length: 388
	}

	internal float scrollableWidth
	{
		 get { } //Length: 388
	}

	[CreateProperty]
	public float scrollDecelerationRate
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	[CreateProperty]
	public Vector2 scrollOffset
	{
		 get { } //Length: 12
		 set { } //Length: 636
	}

	[CreateProperty]
	public TouchScrollBehavior touchScrollBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 240
	}

	[CreateProperty]
	public float verticalPageSize
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	public Scroller verticalScroller
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CreateProperty]
	public ScrollerVisibility verticalScrollerVisibility
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	private static ScrollView() { }

	public ScrollView() { }

	public ScrollView(ScrollViewMode scrollViewMode) { }

	[CompilerGenerated]
	private void <.ctor>b__148_0(float value) { }

	[CompilerGenerated]
	private void <.ctor>b__148_1(float value) { }

	private void AdjustScrollers() { }

	internal void ApplyScrollInertia() { }

	private void ApplyScrollTo(VisualElement child) { }

	private bool ApplyTouchScrolling(Vector2 newScrollOffset) { }

	private static float ComputeElasticOffset(float deltaPointer, float initialScrollOffset, float lowLimit, float hardLowLimit, float highLimit, float hardHighLimit) { }

	private void ComputeInitialSpringBackVelocity() { }

	internal TouchScrollingResult ComputeTouchScrolling(Vector2 position) { }

	private void ExecuteElasticSpringAnimation() { }

	public override VisualElement get_contentContainer() { }

	[CompilerGenerated]
	public VisualElement get_contentViewport() { }

	public long get_elasticAnimationIntervalMs() { }

	public float get_elasticity() { }

	private bool get_hasInertia() { }

	public float get_horizontalPageSize() { }

	[CompilerGenerated]
	public Scroller get_horizontalScroller() { }

	public ScrollerVisibility get_horizontalScrollerVisibility() { }

	internal bool get_isHorizontalScrollDisplayed() { }

	internal bool get_isVerticalScrollDisplayed() { }

	public ScrollViewMode get_mode() { }

	public float get_mouseWheelScrollSize() { }

	internal bool get_needsHorizontal() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool get_needsVertical() { }

	public NestedInteractionKind get_nestedInteractionKind() { }

	internal float get_scrollableHeight() { }

	internal float get_scrollableWidth() { }

	public float get_scrollDecelerationRate() { }

	public Vector2 get_scrollOffset() { }

	public TouchScrollBehavior get_touchScrollBehavior() { }

	public float get_verticalPageSize() { }

	[CompilerGenerated]
	public Scroller get_verticalScroller() { }

	public ScrollerVisibility get_verticalScrollerVisibility() { }

	private float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax) { }

	private float GetXDeltaOffset(VisualElement child) { }

	private float GetYDeltaOffset(VisualElement child) { }

	private void InitTouchScrolling(Vector2 position, int pointerId) { }

	private void MarkSingleLineHeightDirty() { }

	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	private void OnGeometryChanged(GeometryChangedEvent evt) { }

	private void OnHorizontalScrollDragElementChanged(GeometryChangedEvent evt) { }

	private void OnHorizontalScrollerSetValueWithoutNotify(float value) { }

	private void OnHorizontalSliderViewDataRestored() { }

	private void OnPointerCancel(PointerCancelEvent evt) { }

	private void OnPointerCapture(PointerCaptureEvent evt) { }

	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	private void OnPointerDown(PointerDownEvent evt) { }

	private void OnPointerMove(PointerMoveEvent evt) { }

	private void OnPointerUp(PointerUpEvent evt) { }

	private void OnRootCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	private void OnRootPointerUp(PointerUpEvent evt) { }

	private void OnScrollersGeometryChanged(GeometryChangedEvent evt) { }

	private void OnScrollWheel(WheelEvent evt) { }

	private void OnVerticalScrollDragElementChanged(GeometryChangedEvent evt) { }

	private void OnVerticalScrollerSetValueWithoutNotify(float value) { }

	private void OnVerticalSliderViewDataRestored() { }

	internal override void OnViewDataReady() { }

	private void PerformDeferredScrollTo() { }

	private void PostPointerUpAnimation() { }

	private void ReadSingleLineHeight() { }

	private bool ReleaseScrolling(int pointerId, IEventHandler target) { }

	private void ResetLayoutPass() { }

	private void ScheduleResetLayoutPass() { }

	public void ScrollTo(VisualElement child) { }

	public void set_elasticAnimationIntervalMs(long value) { }

	public void set_elasticity(float value) { }

	public void set_horizontalPageSize(float value) { }

	public void set_horizontalScrollerVisibility(ScrollerVisibility value) { }

	public void set_mode(ScrollViewMode value) { }

	public void set_mouseWheelScrollSize(float value) { }

	public void set_nestedInteractionKind(NestedInteractionKind value) { }

	public void set_scrollDecelerationRate(float value) { }

	public void set_scrollOffset(Vector2 value) { }

	public void set_touchScrollBehavior(TouchScrollBehavior value) { }

	public void set_verticalPageSize(float value) { }

	public void set_verticalScrollerVisibility(ScrollerVisibility value) { }

	private void SetScrollViewMode(ScrollViewMode mode) { }

	private bool ShouldDeferScrollTo() { }

	private void SpringBack() { }

	private void StartDeferredScrollTo(VisualElement target) { }

	private void StopDeferredScrollTo() { }

	internal void UpdateContentViewTransform() { }

	private void UpdateElasticBehaviour() { }

	private void UpdateHorizontalSliderPageSize() { }

	internal void UpdateScrollers(bool displayHorizontal, bool displayVertical) { }

	private void UpdateTouchScrollingBounds() { }

	private void UpdateVerticalSliderPageSize() { }

}

