namespace UnityEngine.UIElements;

public interface IRuntimePanel : T2, T
{
	[CompilerGenerated]
	private static CodeStrippingSafeUIElementsRuntimeUtility <uIElementsRuntimeUtility>k__BackingField; //Field offset: 0x0

	internal event Action destroyed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	internal bool disposed
	{
		 get { } //Length: 0
	}

	internal bool isFlat
	{
		 get { } //Length: 0
	}

	internal string name
	{
		 get { } //Length: 0
	}

	public PanelSettings panelSettings
	{
		 get { } //Length: 0
	}

	internal static IPointerDeviceState pointerDeviceState
	{
		 get { } //Length: 152
	}

	internal int resolvedSortingIndex
	{
		 get { } //Length: 0
	}

	public GameObject selectableGameObject
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal float sortingPriority
	{
		 get { } //Length: 0
	}

	internal int targetDisplay
	{
		 get { } //Length: 0
	}

	internal static CodeStrippingSafeUIElementsRuntimeUtility uIElementsRuntimeUtility
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 88
	}

	internal IEventHandler visualTree_as_IEventHandler
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	internal void add_destroyed(Action value) { }

	internal void Blur() { }

	internal void CommitElementUnderPointers() { }

	internal void Focus() { }

	internal bool get_disposed() { }

	internal bool get_isFlat() { }

	internal string get_name() { }

	public PanelSettings get_panelSettings() { }

	internal static IPointerDeviceState get_pointerDeviceState() { }

	internal int get_resolvedSortingIndex() { }

	public GameObject get_selectableGameObject() { }

	internal float get_sortingPriority() { }

	internal int get_targetDisplay() { }

	[CompilerGenerated]
	internal static CodeStrippingSafeUIElementsRuntimeUtility get_uIElementsRuntimeUtility() { }

	internal IEventHandler get_visualTree_as_IEventHandler() { }

	internal IEventHandler GetLeafFocusedElement() { }

	internal IEventHandler Pick(Vector2 point, int pointerId) { }

	internal void PointerEntersPanel(int pointerId, Vector3 position) { }

	internal void PointerLeavesPanel(int pointerId) { }

	internal void RegisterRootFocusCallback(Action callback) { }

	[CompilerGenerated]
	internal void remove_destroyed(Action value) { }

	internal bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector3 panelPosition, bool allowOutside = null) { }

	internal bool SendKeyboardEvent(bool isKeyDown, char character, KeyCode keyCode, EventModifiers modifiers, IEventHandler target) { }

	internal bool SendNavigationEvent(NavigationEventType eventType, IEventHandler target, NavigationDeviceType deviceType, EventModifiers modifiers, Vector2 moveVector = null, NavigationMoveDirection moveDirection = null) { }

	internal bool SendPointerCancelEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	internal bool SendPointerDownEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer, Camera camera) { }

	internal bool SendPointerMoveEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	internal bool SendPointerUpEvent(IPointerEvent eventData, IEventHandler target, IEventHandler elementUnderPointer) { }

	internal bool SendWheelEvent(Vector2 scrollDelta, IPointerEvent eventData) { }

	public void set_selectableGameObject(GameObject value) { }

	[CompilerGenerated]
	internal static void set_uIElementsRuntimeUtility(CodeStrippingSafeUIElementsRuntimeUtility value) { }

	internal void SetTopElementUnderPointer(int pointerId, IEventHandler element, Vector2 position) { }

	internal void UnregisterRootFocusCallback(Action callback) { }

}

