namespace UnityEngine.UIElements;

internal class DefaultEventSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Event, EventBase> <>9__28_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "scrollDelta"})]
		public static Func<Vector3, Vector3, ValueTuple<EventModifiers, Vector2>, EventBase> <>9__28_1; //Field offset: 0x10
		public static Func<Vector3, Vector3, Event, EventBase> <>9__28_2; //Field offset: 0x18
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "targetDisplay"})]
		public static Func<Vector3, Vector3, ValueTuple<EventModifiers, Nullable<int>>, EventBase> <>9__29_0; //Field offset: 0x20
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
		public static Func<Vector3, Vector3, ValueTuple<int, int, EventModifiers, Nullable<int>>, EventBase> <>9__29_1; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
		public static Func<Vector3, Vector3, ValueTuple<int, int, EventModifiers, Nullable<int>>, EventBase> <>9__29_2; //Field offset: 0x30
		public static Func<LegacyInputProcessor, EventBase> <>9__30_0; //Field offset: 0x38
		public static Func<LegacyInputProcessor, EventBase> <>9__30_1; //Field offset: 0x40
		public static Func<LegacyInputProcessor, EventBase> <>9__30_2; //Field offset: 0x48
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"touch", "pointerId", "targetDisplay"})]
		public static Func<Vector3, Vector3, ValueTuple<Touch, int, Nullable<int>>, EventBase> <>9__31_0; //Field offset: 0x50
		public static Func<Vector3, Vector3, PenData, EventBase> <>9__32_0; //Field offset: 0x58
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "modifiers", "input"})]
		public static Func<ValueTuple<Direction, EventModifiers, IInput>, EventBase> <>9__39_0; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal EventBase <ProcessMouseEvents>b__29_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<EventModifiers, Nullable<int>> t) { }

		internal EventBase <ProcessMouseEvents>b__29_1(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<int, int, EventModifiers, Nullable<int>> t) { }

		internal EventBase <ProcessMouseEvents>b__29_2(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<int, int, EventModifiers, Nullable<int>> t) { }

		internal EventBase <ProcessPenEvents>b__32_0(Vector3 panelPosition, Vector3 panelDelta, PenData _pen) { }

		internal EventBase <ProcessTabEvent>b__39_0(ValueTuple<Direction, EventModifiers, IInput> t) { }

		internal EventBase <ProcessTouchEvents>b__31_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Touch, int, Nullable<int>> t) { }

		internal EventBase <SendIMGUIEvents>b__28_0(Event e) { }

		internal EventBase <SendIMGUIEvents>b__28_1(Vector3 panelPosition, Vector3 _, ValueTuple<EventModifiers, Vector2> t) { }

		internal EventBase <SendIMGUIEvents>b__28_2(Vector3 panelPosition, Vector3 panelDelta, Event evt) { }

		internal EventBase <SendInputEvents>b__30_0(LegacyInputProcessor self) { }

		internal EventBase <SendInputEvents>b__30_1(LegacyInputProcessor self) { }

		internal EventBase <SendInputEvents>b__30_2(LegacyInputProcessor self) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__60_0() { }

	}

	internal struct FocusBasedEventSequenceContext : T2
	{
		private DefaultEventSystem es; //Field offset: 0x0

		public FocusBasedEventSequenceContext(DefaultEventSystem es) { }

		public void Dispose() { }

	}

	private class InputForUIProcessor
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple<PointerEvent, int, float>, EventBase> <>9__9_0; //Field offset: 0x8
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple<PointerEvent, int, float>, EventBase> <>9__9_1; //Field offset: 0x10
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple<PointerEvent, int, float>, EventBase> <>9__9_2; //Field offset: 0x18
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, ValueTuple<PointerEvent, int, float>, EventBase> <>9__9_3; //Field offset: 0x20
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"move", "deviceType", "mod"})]
			public static Func<ValueTuple<Vector2, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_2; //Field offset: 0x28
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "deviceType", "mod"})]
			public static Func<ValueTuple<Direction, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_3; //Field offset: 0x30
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_0; //Field offset: 0x38
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_1; //Field offset: 0x40
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple<EventModifiers, KeyCode>, EventBase> <>9__11_0; //Field offset: 0x48
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple<EventModifiers, KeyCode>, EventBase> <>9__11_1; //Field offset: 0x50
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "character"})]
			public static Func<ValueTuple<EventModifiers, char>, EventBase> <>9__12_0; //Field offset: 0x58

			private static <>c() { }

			public <>c() { }

			internal EventBase <ProcessKeyEvent>b__11_0(ValueTuple<EventModifiers, KeyCode> t) { }

			internal EventBase <ProcessKeyEvent>b__11_1(ValueTuple<EventModifiers, KeyCode> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_0(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_1(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_2(ValueTuple<Vector2, NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessNavigationEvent>b__10_3(ValueTuple<Direction, NavigationDeviceType, EventModifiers> t) { }

			internal EventBase <ProcessPointerEvent>b__9_0(Vector3 panelPosition, ValueTuple<PointerEvent, int, float> t) { }

			internal EventBase <ProcessPointerEvent>b__9_1(Vector3 panelPosition, ValueTuple<PointerEvent, int, float> t) { }

			internal EventBase <ProcessPointerEvent>b__9_2(Vector3 panelPosition, ValueTuple<PointerEvent, int, float> t) { }

			internal EventBase <ProcessPointerEvent>b__9_3(Vector3 panelPosition, ValueTuple<PointerEvent, int, float> t) { }

			internal EventBase <ProcessTextInputEvent>b__12_0(ValueTuple<EventModifiers, char> t) { }

		}

		private struct FocusedElement
		{
			public VisualElement m_SubTreeRoot; //Field offset: 0x0
			public VisualElement m_FocusedElement; //Field offset: 0x8

		}

		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x10
		private DiscreteTime m_LastPointerTimestamp; //Field offset: 0x18
		private DiscreteTime m_NextPointerTimestamp; //Field offset: 0x20
		private readonly Queue<Event> m_EventList; //Field offset: 0x28

		public InputForUIProcessor(DefaultEventSystem eventSystem) { }

		[CompilerGenerated]
		private EventBase <ProcessPointerEvent>b__9_4(Vector3 panelPosition, ValueTuple<PointerEvent, int, float> t) { }

		private EventModifiers GetModifiers(EventModifiers eventModifiers) { }

		public bool OnEvent(in Event ev) { }

		private void ProcessCommandEvent(CommandEvent commandEvent) { }

		private void ProcessIMECompositionEvent(IMECompositionEvent compositionEvent) { }

		public void ProcessInputForUIEvents() { }

		private void ProcessKeyEvent(KeyEvent keyEvent) { }

		private void ProcessNavigationEvent(NavigationEvent navigationEvent) { }

		private void ProcessPointerEvent(PointerEvent pointerEvent) { }

		private void ProcessTextInputEvent(TextInputEvent textInputEvent) { }

		public void Reset() { }

	}

	internal class LegacyInputProcessor
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public IMECompositionEvent compositionEvent; //Field offset: 0x10

			public <>c__DisplayClass14_0() { }

			internal EventBase <ProcessIMECompositionEvent>b__0(int _) { }

		}

		internal interface IInput
		{

			public bool anyKey
			{
				 get { } //Length: 0
			}

			public float doubleClickTime
			{
				 get { } //Length: 0
			}

			public int mouseButtonCount
			{
				 get { } //Length: 0
			}

			public Vector3 mousePosition
			{
				 get { } //Length: 0
			}

			public bool mousePresent
			{
				 get { } //Length: 0
			}

			public int touchCount
			{
				 get { } //Length: 0
			}

			public float unscaledTime
			{
				 get { } //Length: 0
			}

			public void ClearLastPenContactEvent() { }

			public bool get_anyKey() { }

			public float get_doubleClickTime() { }

			public int get_mouseButtonCount() { }

			public Vector3 get_mousePosition() { }

			public bool get_mousePresent() { }

			public int get_touchCount() { }

			public float get_unscaledTime() { }

			public float GetAxisRaw(string axis) { }

			public bool GetButtonDown(string button) { }

			public PenData GetLastPenContactEvent() { }

			public bool GetMouseButtonDown(int button) { }

			public bool GetMouseButtonUp(int button) { }

			public Touch GetTouch(int index) { }

		}

		private class Input : T2
		{

			public bool anyKey
			{
				 get { } //Length: 8
			}

			public float doubleClickTime
			{
				 get { } //Length: 36
			}

			public int mouseButtonCount
			{
				 get { } //Length: 8
			}

			public Vector3 mousePosition
			{
				 get { } //Length: 8
			}

			public bool mousePresent
			{
				 get { } //Length: 8
			}

			public int touchCount
			{
				 get { } //Length: 8
			}

			public float unscaledTime
			{
				 get { } //Length: 8
			}

			public Input() { }

			public void ClearLastPenContactEvent() { }

			public bool get_anyKey() { }

			public float get_doubleClickTime() { }

			public int get_mouseButtonCount() { }

			public Vector3 get_mousePosition() { }

			public bool get_mousePresent() { }

			public int get_touchCount() { }

			public float get_unscaledTime() { }

			public float GetAxisRaw(string axis) { }

			public bool GetButtonDown(string button) { }

			public PenData GetLastPenContactEvent() { }

			public bool GetMouseButtonDown(int button) { }

			public bool GetMouseButtonUp(int button) { }

			public Touch GetTouch(int index) { }

		}

		private class NoInput : T
		{

			public bool anyKey
			{
				 get { } //Length: 8
			}

			public float doubleClickTime
			{
				 get { } //Length: 12
			}

			public int mouseButtonCount
			{
				 get { } //Length: 8
			}

			public Vector3 mousePosition
			{
				 get { } //Length: 16
			}

			public bool mousePresent
			{
				 get { } //Length: 8
			}

			public int touchCount
			{
				 get { } //Length: 8
			}

			public float unscaledTime
			{
				 get { } //Length: 8
			}

			public NoInput() { }

			public void ClearLastPenContactEvent() { }

			public bool get_anyKey() { }

			public float get_doubleClickTime() { }

			public int get_mouseButtonCount() { }

			public Vector3 get_mousePosition() { }

			public bool get_mousePresent() { }

			public int get_touchCount() { }

			public float get_unscaledTime() { }

			public float GetAxisRaw(string axis) { }

			public bool GetButtonDown(string button) { }

			public PenData GetLastPenContactEvent() { }

			public bool GetMouseButtonDown(int button) { }

			public bool GetMouseButtonUp(int button) { }

			public Touch GetTouch(int index) { }

		}

		private bool m_SendingTouchEvents; //Field offset: 0x10
		private bool m_SendingPenEvent; //Field offset: 0x11
		private EventModifiers m_CurrentModifiers; //Field offset: 0x14
		private int m_LastMousePressButton; //Field offset: 0x18
		private float m_NextMousePressTime; //Field offset: 0x1C
		private int m_LastMouseClickCount; //Field offset: 0x20
		private Vector2 m_LastMousePosition; //Field offset: 0x24
		private bool m_MouseProcessedAtLeastOnce; //Field offset: 0x2C
		private Dictionary<int, int> m_TouchFingerIdToFingerIndex; //Field offset: 0x30
		private int m_TouchNextFingerIndex; //Field offset: 0x38
		private IInput m_Input; //Field offset: 0x40
		private readonly Event m_Event; //Field offset: 0x48
		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x50
		private int m_ConsecutiveMoveCount; //Field offset: 0x58
		private Vector2 m_LastMoveVector; //Field offset: 0x5C
		private float m_PrevActionTime; //Field offset: 0x64
		private bool m_IsMoveFromKeyboard; //Field offset: 0x68

		public IInput input
		{
			 get { } //Length: 64
		}

		private EventModifiers m_CurrentPointerModifiers
		{
			 get { } //Length: 12
		}

		public LegacyInputProcessor(DefaultEventSystem eventSystem) { }

		public IInput get_input() { }

		private EventModifiers get_m_CurrentPointerModifiers() { }

		public IInput GetDefaultInput() { }

		private Vector2 GetRawMoveVector() { }

		private static EventBase MakePenEvent(PenData pen, EventModifiers modifiers, int targetDisplay) { }

		private static EventBase MakeTouchEvent(Touch touch, int pointerId, EventModifiers modifiers, int targetDisplay) { }

		public void ProcessLegacyInputEvents() { }

		private void ProcessMouseEvents() { }

		private bool ProcessPenEvents() { }

		private void ProcessTabEvent(Event e, EventModifiers modifiers) { }

		private bool ProcessTouchEvents() { }

		private void SendIMGUIEvents() { }

		private void SendInputEvents() { }

		private bool ShouldSendMoveFromInput() { }

	}

	public enum UpdateMode : int
	{
		Always = null,
		IgnoreIfAppNotFocused = null,
	}

	internal static Func<bool> IsEditorRemoteConnected; //Field offset: 0x0
	private static readonly Vector3 s_InvalidPanelCoordinates; //Field offset: 0x8
	private Panel m_FocusedPanel; //Field offset: 0x10
	private Panel m_PreviousFocusedPanel; //Field offset: 0x18
	private Focusable m_PreviousFocusedElement; //Field offset: 0x20
	internal int m_UpdateFrameCount; //Field offset: 0x28
	private LegacyInputProcessor m_LegacyInputProcessor; //Field offset: 0x30
	private InputForUIProcessor m_InputForUIProcessor; //Field offset: 0x38
	private bool m_IsInputReady; //Field offset: 0x40
	private bool m_UseInputForUI; //Field offset: 0x41
	private bool m_IsInputForUIActive; //Field offset: 0x42
	private IScreenRaycaster m_Raycaster; //Field offset: 0x48
	public float worldSpaceMaxDistance; //Field offset: 0x50
	public int worldSpaceLayers; //Field offset: 0x54
	internal bool verbose; //Field offset: 0x58
	internal bool logToGameScreen; //Field offset: 0x59
	private Label m_LogLabel; //Field offset: 0x60
	private List<string> m_LogLines; //Field offset: 0x68

	public Panel focusedPanel
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	private InputForUIProcessor inputForUIProcessor
	{
		 get { } //Length: 116
	}

	private bool isAppFocused
	{
		 get { } //Length: 80
	}

	internal bool isInputReady
	{
		 set { } //Length: 36
	}

	internal LegacyInputProcessor legacyInputProcessor
	{
		 get { } //Length: 116
	}

	public IScreenRaycaster raycaster
	{
		 get { } //Length: 112
	}

	private static DefaultEventSystem() { }

	public DefaultEventSystem() { }

	internal void FindTargetAtPosition(Vector2 mousePosition, Vector2 delta, int pointerId, Nullable<int> targetDisplay, out VisualElement target, out BaseRuntimePanel targetPanel, out Vector3 targetPanelPosition, out VisualElement elementUnderPointer, out Camera camera) { }

	internal void FindTargetAtRay(Ray worldRay, float maxDistance, int pointerId, out VisualElement target, out BaseRuntimePanel targetPanel, out Vector3 targetPanelPosition, out VisualElement elementUnderPointer) { }

	internal FocusBasedEventSequenceContext FocusBasedEventSequence() { }

	public Panel get_focusedPanel() { }

	private InputForUIProcessor get_inputForUIProcessor() { }

	private bool get_isAppFocused() { }

	internal LegacyInputProcessor get_legacyInputProcessor() { }

	public IScreenRaycaster get_raycaster() { }

	private Vector3 GetPanelPosition(VisualElement pickedElement, IPanelComponent panelComponent, Ray worldRay) { }

	private void InitInputProcessor() { }

	private void Log(object o) { }

	private void LogToGameScreen(string s) { }

	private void LogWarning(object o) { }

	internal void OnFocusEvent(RuntimePanel panel, FocusEvent evt) { }

	private void RemoveInputProcessor() { }

	internal void SendFocusBasedEvent(Func<TArg, EventBase> evtFactory, TArg arg) { }

	internal void SendPositionBasedEvent(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<int> targetDisplay, Func<Vector3, Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = null) { }

	internal void SendPositionBasedEvent(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<int> targetDisplay, Func<Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = null) { }

	internal void SendRayBasedEvent(Ray worldRay, float maxDistance, int pointerId, Func<Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = null) { }

	public void set_focusedPanel(Panel value) { }

	internal void set_isInputReady(bool value) { }

	private bool ShouldIgnoreEventsOnAppNotFocused() { }

	public void Update(UpdateMode updateMode = null) { }

	private void UpdateFocusedPanel(Panel runtimePanel) { }

	private void UpdateWorldSpacePointers() { }

}

