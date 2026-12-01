namespace UnityEngine.InputSystem.Plugins.InputForUI;

internal class InputSystemProvider : PlayFabRequestEvent<ReportItemRequest>
{
	public static class Actions
	{
		public static readonly string PointAction; //Field offset: 0x0
		public static readonly string MoveAction; //Field offset: 0x8
		public static readonly string SubmitAction; //Field offset: 0x10
		public static readonly string CancelAction; //Field offset: 0x18
		public static readonly string LeftClickAction; //Field offset: 0x20
		public static readonly string MiddleClickAction; //Field offset: 0x28
		public static readonly string RightClickAction; //Field offset: 0x30
		public static readonly string ScrollWheelAction; //Field offset: 0x38

		private static Actions() { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private const uint k_DefaultPlayerId = null; //Field offset: 0x0
	private const float kScrollUGUIScaleFactor = null; //Field offset: 0x0
	private const float k_SmallestReportedMovementSqrDist = null; //Field offset: 0x0
	private static Action<InputActionAsset> s_OnRegisterActions; //Field offset: 0x0
	private InputEventPartialProvider m_InputEventPartialProvider; //Field offset: 0x10
	private DefaultInputActions m_DefaultInputActions; //Field offset: 0x18
	private InputActionAsset m_InputActionAsset; //Field offset: 0x20
	private InputAction m_PointAction; //Field offset: 0x28
	private InputAction m_MoveAction; //Field offset: 0x30
	private InputAction m_SubmitAction; //Field offset: 0x38
	private InputAction m_CancelAction; //Field offset: 0x40
	private InputAction m_LeftClickAction; //Field offset: 0x48
	private InputAction m_MiddleClickAction; //Field offset: 0x50
	private InputAction m_RightClickAction; //Field offset: 0x58
	private InputAction m_ScrollWheelAction; //Field offset: 0x60
	private InputAction m_NextPreviousAction; //Field offset: 0x68
	private List<Event> m_Events; //Field offset: 0x70
	private PointerState m_MouseState; //Field offset: 0x78
	private PointerState m_PenState; //Field offset: 0xA0
	private bool m_SeenPenEvents; //Field offset: 0xC8
	private PointerState m_TouchState; //Field offset: 0xD0
	private bool m_SeenTouchEvents; //Field offset: 0xF8
	private NavigationEventRepeatHelper m_RepeatHelper; //Field offset: 0x100
	private bool m_ResetSeenEventsOnUpdate; //Field offset: 0x108

	private DiscreteTime m_CurrentTime
	{
		 get { } //Length: 24
	}

	private EventModifiers m_EventModifiers
	{
		 get { } //Length: 24
	}

	public uint playerCount
	{
		 get { } //Length: 8
	}

	private static InputSystemProvider() { }

	public InputSystemProvider() { }

	public bool ActionAssetIsNotNull() { }

	private static void Bootstrap() { }

	private void DirectionNavigation(DiscreteTime currentTime) { }

	private void DispatchFromCallback(in Event ev) { }

	private InputAction FindActionAndRegisterCallback(string actionNameOrId, Action<CallbackContext> callback = null) { }

	private static int FindTouchFingerIndex(Touchscreen touchscreen, CallbackContext ctx) { }

	private DiscreteTime get_m_CurrentTime() { }

	private EventModifiers get_m_EventModifiers() { }

	public uint get_playerCount() { }

	private InputDevice GetActiveDeviceFromDirection(Direction direction) { }

	private EventSource GetEventSource(InputDevice device) { }

	private EventSource GetEventSource(CallbackContext ctx) { }

	private PointerState GetPointerStateForSource(EventSource eventSource) { }

	public void Initialize() { }

	public void OnActionsChange() { }

	private void OnCancelPerformed(CallbackContext ctx) { }

	private void OnClickPerformed(CallbackContext ctx, EventSource eventSource, Button button) { }

	public void OnFocusChanged(bool focus) { }

	private void OnLeftClickPerformed(CallbackContext ctx) { }

	private void OnMiddleClickPerformed(CallbackContext ctx) { }

	private void OnPointerPerformed(CallbackContext ctx) { }

	private void OnRightClickPerformed(CallbackContext ctx) { }

	private void OnScrollWheelPerformed(CallbackContext ctx) { }

	private void OnSubmitPerformed(CallbackContext ctx) { }

	private ValueTuple<Vector2, bool> ReadCurrentNavigationMoveVector() { }

	private Direction ReadNextPreviousDirection() { }

	private void RegisterActions() { }

	private void RegisterFixedActions() { }

	public bool RequestCurrentState(Type type) { }

	private void ResetSeenEvents() { }

	internal static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay) { }

	private void SelectInputActionAsset() { }

	internal static void SetOnRegisterActions(Action<InputActionAsset> callback) { }

	public void Shutdown() { }

	private static int SortEvents(Event a, Event b) { }

	private PointerEvent ToPointerStateEvent(DiscreteTime currentTime, in PointerState state, EventSource eventSource) { }

	private void UnregisterAction(ref InputAction action, Action<CallbackContext> callback = null) { }

	private void UnregisterActions() { }

	private void UnregisterFixedActions() { }

	public void Update() { }

}

