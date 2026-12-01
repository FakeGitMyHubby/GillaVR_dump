namespace UnityEngine.InputForUI;

internal class InputManagerProvider : PlayFabRequestEvent<LoginWithEmailAddressRequest>
{
	private sealed class <>c__DisplayClass8_0
	{
		public EventConsumer handler; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal bool <Unsubscribe>b__0(Registration x) { }

	}

	private struct ButtonEventsIterator : T
	{
		private uint _mask; //Field offset: 0x0
		private int _bit; //Field offset: 0x4

		public bool Current
		{
			 get { } //Length: 16
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 48
		}

		public static ButtonEventsIterator FromState(bool previous, bool down, bool up, bool current) { }

		public bool get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Configuration
	{
		public string HorizontalAxis; //Field offset: 0x0
		public string VerticalAxis; //Field offset: 0x8
		public string SubmitButton; //Field offset: 0x10
		public string CancelButton; //Field offset: 0x18
		public string NavigateNextButton; //Field offset: 0x20
		public string NavigatePreviousButton; //Field offset: 0x28
		public float InputActionsPerSecond; //Field offset: 0x30
		public float RepeatDelay; //Field offset: 0x34

		public static Configuration GetDefaultConfiguration() { }

	}

	internal interface IInput
	{

		public string compositionString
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

		public Vector2 mouseScrollDelta
		{
			 get { } //Length: 0
		}

		public int touchCount
		{
			 get { } //Length: 0
		}

		public bool touchSupported
		{
			 get { } //Length: 0
		}

		public string get_compositionString() { }

		public Vector3 get_mousePosition() { }

		public bool get_mousePresent() { }

		public Vector2 get_mouseScrollDelta() { }

		public int get_touchCount() { }

		public bool get_touchSupported() { }

		public float GetAxisRaw(string axis) { }

		public bool GetButtonDown(string button) { }

		public bool GetKey(KeyCode keyCode) { }

		public PenData GetLastPenContactEvent() { }

		public bool GetMouseButton(int button) { }

		public bool GetMouseButtonDown(int button) { }

		public bool GetMouseButtonUp(int button) { }

		public Touch GetTouch(int index) { }

	}

	private class Input : PlayFabRequestEvent<LoginWithEmailAddressRequest>
	{

		public string compositionString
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

		public Vector2 mouseScrollDelta
		{
			 get { } //Length: 8
		}

		public int touchCount
		{
			 get { } //Length: 8
		}

		public bool touchSupported
		{
			 get { } //Length: 8
		}

		public Input() { }

		public string get_compositionString() { }

		public Vector3 get_mousePosition() { }

		public bool get_mousePresent() { }

		public Vector2 get_mouseScrollDelta() { }

		public int get_touchCount() { }

		public bool get_touchSupported() { }

		public float GetAxisRaw(string axis) { }

		public bool GetButtonDown(string button) { }

		public bool GetKey(KeyCode key) { }

		public PenData GetLastPenContactEvent() { }

		public bool GetMouseButton(int button) { }

		public bool GetMouseButtonDown(int button) { }

		public bool GetMouseButtonUp(int button) { }

		public Touch GetTouch(int index) { }

	}

	internal interface ITime
	{

		public RationalTime timeAsRational
		{
			 get { } //Length: 0
		}

		public RationalTime get_timeAsRational() { }

	}

	private InputEventPartialProvider _inputEventPartialProvider; //Field offset: 0x10
	private string _compositionString; //Field offset: 0x18
	private Configuration _configuration; //Field offset: 0x20
	private IInput _input; //Field offset: 0x58
	private ITime _time; //Field offset: 0x60
	private NavigationEventRepeatHelper _navigationEventRepeatHelper; //Field offset: 0x68
	private PointerState _mouseState; //Field offset: 0x70
	private bool _isPenPresent; //Field offset: 0x98
	private bool _seenAtLeastOnePenPosition; //Field offset: 0x99
	private Vector2 _lastSeenPenPositionForDetection; //Field offset: 0x9C
	private PointerState _penState; //Field offset: 0xA8
	private PenData _lastPenData; //Field offset: 0xD0
	private Dictionary<int, int> _touchFingerIdToFingerIndex; //Field offset: 0xF8
	private int _touchNextFingerIndex; //Field offset: 0x100
	private PointerState _touchState; //Field offset: 0x108

	private EventModifiers _eventModifiers
	{
		 get { } //Length: 24
	}

	public InputManagerProvider() { }

	internal static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth) { }

	private void CheckIfIMEChanged(DiscreteTime currentTime) { }

	private void CheckMouseEvents(DiscreteTime currentTime, bool muted = null) { }

	private void CheckMouseScroll(DiscreteTime currentTime) { }

	private bool CheckPenEvent(DiscreteTime currentTime, in PenData currentPenData) { }

	private bool CheckTouchEvents(DiscreteTime currentTime) { }

	private void DetectPen() { }

	private void DirectionNavigation(DiscreteTime currentTime) { }

	private EventModifiers get__eventModifiers() { }

	private EventSource GetEventSourceFromPressedKey() { }

	public void Initialize() { }

	private float InputManagerGetAxisRawOrDefault(string axisName) { }

	private bool InputManagerGetButtonDownOrDefault(string axisName) { }

	private bool InputManagerJoystickWasPressed() { }

	private bool InputManagerKeyboardWasPressed() { }

	private static Vector2 MultiDisplayBottomLeftToPanelPosition(Vector2 position, out int targetDisplay) { }

	private static Vector2 MultiDisplayToLocalScreenPosition(Vector2 position, out Nullable<int> targetDisplay) { }

	private void NextPreviousNavigation(DiscreteTime currentTime) { }

	public void OnFocusChanged(bool focus) { }

	private static Button PenStatusToButton(PenStatus status) { }

	private ValueTuple<Vector2, bool> ReadCurrentNavigationMoveVector() { }

	private static Vector2 ScreenBottomLeftToPanelDelta(Vector2 delta) { }

	private static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay) { }

	public void Shutdown() { }

	private void SubmitCancelNavigation(DiscreteTime currentTime) { }

	internal static float TiltToAltitude(Vector2 tilt) { }

	internal static float TiltToAzimuth(Vector2 tilt) { }

	private IMECompositionEvent ToIMECompositionEvent(DiscreteTime currentTime, string compositionString) { }

	public void Update() { }

}

