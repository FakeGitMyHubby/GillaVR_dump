namespace UnityEngine.UIElements;

public class IMGUIContainer : VisualElement, T2
{
	internal struct NotUITKScope : T
	{
		private bool wasUITK; //Field offset: 0x0

		public NotUITKScope() { }

		public void Dispose() { }

	}

	public struct PickResult
	{
		public static readonly PickResult Empty; //Field offset: 0x0
		public Collider collider; //Field offset: 0x0
		public IPanelComponent panelComponent; //Field offset: 0x8
		public VisualElement pickedElement; //Field offset: 0x10
		public float distance; //Field offset: 0x18
		public Vector3 normal; //Field offset: 0x1C
		public Vector3 point; //Field offset: 0x28
		public Vector3 localPoint; //Field offset: 0x34

		private static PickResult() { }

		internal void ComputeCollisionData(Ray ray) { }

	}

	internal struct UITKScope : T2
	{
		private bool wasUITK; //Field offset: 0x0

		public UITKScope() { }

		public void Dispose() { }

	}

	internal static readonly BindingId cullingEnabledProperty; //Field offset: 0x0
	internal static readonly BindingId contextTypeProperty; //Field offset: 0x98
	public static readonly string ussClassName; //Field offset: 0x130
	internal static readonly string ussFoldoutChildDepthClassName; //Field offset: 0x138
	internal static readonly int ussFoldoutMaxDepth; //Field offset: 0x140
	internal static readonly List<string> ussFoldoutChildDepthClassNames; //Field offset: 0x148
	private static readonly ProfilerMarker k_OnGUIMarker; //Field offset: 0x150
	private static readonly ProfilerMarker k_ImmediateCallbackMarker; //Field offset: 0x158
	private static Event s_DefaultMeasureEvent; //Field offset: 0x160
	private static Event s_MeasureEvent; //Field offset: 0x168
	private static Event s_CurrentEvent; //Field offset: 0x170
	private Action m_OnGUIHandler; //Field offset: 0x1B0
	private ObjectGUIState m_ObjectGUIState; //Field offset: 0x1B8
	internal bool useOwnerObjectGUIState; //Field offset: 0x1C0
	[CompilerGenerated]
	private Rect <lastWorldClip>k__BackingField; //Field offset: 0x1C4
	private bool m_CullingEnabled; //Field offset: 0x1D4
	private bool m_IsFocusDelegated; //Field offset: 0x1D5
	private bool m_RefreshCachedLayout; //Field offset: 0x1D6
	private LayoutCache m_Cache; //Field offset: 0x1D8
	private Rect m_CachedClippingRect; //Field offset: 0x1E0
	private Matrix4x4 m_CachedTransform; //Field offset: 0x1F0
	private ContextType m_ContextType; //Field offset: 0x230
	private bool lostFocus; //Field offset: 0x234
	private bool receivedFocus; //Field offset: 0x235
	private FocusChangeDirection focusChangeDirection; //Field offset: 0x238
	private bool hasFocusableControls; //Field offset: 0x240
	private int newKeyboardFocusControlID; //Field offset: 0x244
	[CompilerGenerated]
	private bool <focusOnlyIfHasFocusableControls>k__BackingField; //Field offset: 0x248
	private GUIGlobals m_GUIGlobals; //Field offset: 0x24C

	private LayoutCache cache
	{
		 get { } //Length: 116
	}

	[CreateProperty]
	public ContextType contextType
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[CreateProperty]
	public bool cullingEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	internal bool focusOnlyIfHasFocusableControls
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal ObjectGUIState guiState
	{
		 get { } //Length: 192
	}

	internal Rect lastWorldClip
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	private float layoutMeasuredHeight
	{
		 get { } //Length: 40
	}

	private float layoutMeasuredWidth
	{
		 get { } //Length: 40
	}

	public Action onGUIHandler
	{
		 get { } //Length: 8
	}

	private static IMGUIContainer() { }

	[CompilerGenerated]
	private void <DoOnGUI>b__60_0() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposeManaged) { }

	private void DoOnGUI(Event evt, Matrix4x4 parentTransform, Rect clippingRect, bool isComputingLayout, Rect layoutSize, Action onGUIHandler, bool canAffectFocus = null) { }

	private LayoutCache get_cache() { }

	public ContextType get_contextType() { }

	public bool get_cullingEnabled() { }

	[CompilerGenerated]
	internal bool get_focusOnlyIfHasFocusableControls() { }

	internal ObjectGUIState get_guiState() { }

	[CompilerGenerated]
	internal Rect get_lastWorldClip() { }

	private float get_layoutMeasuredHeight() { }

	private float get_layoutMeasuredWidth() { }

	public Action get_onGUIHandler() { }

	private Rect GetCurrentClipRect() { }

	private static void GetCurrentTransformAndClip(IMGUIContainer container, Event evt, out Matrix4x4 transform, out Rect clipRect) { }

	private bool HandleIMGUIEvent(Event e, Matrix4x4 worldTransform, Rect clippingRect, Action onGUIHandler, bool canAffectFocus) { }

	internal bool HandleIMGUIEvent(Event e, Action onGUIHandler, bool canAffectFocus) { }

	internal bool HandleIMGUIEvent(Event e, bool canAffectFocus) { }

	private bool IsContainerCapturingTheMouse() { }

	private static bool IsDockAreaMouseUp(EventBase evt) { }

	private bool IsEventInsideLocalWindow(EventBase evt) { }

	private bool IsLocalEvent(EventBase evt) { }

	public void MarkDirtyLayout() { }

	private void RestoreGlobals() { }

	private void SaveGlobals() { }

	internal bool SendEventToIMGUI(EventBase evt, bool canAffectFocus = null, bool verifyBounds = null) { }

	private bool SendEventToIMGUIRaw(EventBase evt, bool canAffectFocus, bool verifyBounds) { }

	public void set_contextType(ContextType value) { }

	public void set_cullingEnabled(bool value) { }

	private bool VerifyBounds(EventBase evt) { }

}

