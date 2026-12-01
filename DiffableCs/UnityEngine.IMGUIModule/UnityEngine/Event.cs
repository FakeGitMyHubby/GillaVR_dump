namespace UnityEngine;

public sealed class Event
{
	internal class TextHandleTuple
	{
		public float lastTimeUsed; //Field offset: 0x10
		public int hashCode; //Field offset: 0x14

		public TextHandleTuple(float lastTimeUsed, int hashCode) { }

	}

	private static Event s_Current; //Field offset: 0x0
	private static Event s_MasterEvent; //Field offset: 0x8
	internal nint m_Ptr; //Field offset: 0x10

	public bool alt
	{
		 get { } //Length: 20
	}

	public int button
	{
		 get { } //Length: 80
	}

	public bool capsLock
	{
		 get { } //Length: 20
	}

	public char character
	{
		 get { } //Length: 80
	}

	public int clickCount
	{
		 get { } //Length: 80
	}

	public bool command
	{
		 get { } //Length: 20
	}

	public string commandName
	{
		 get { } //Length: 304
		 set { } //Length: 504
	}

	public bool control
	{
		 get { } //Length: 20
	}

	public static Event current
	{
		 get { } //Length: 72
		 set { } //Length: 160
	}

	public Vector2 delta
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	public int displayIndex
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public bool functionKey
	{
		 get { } //Length: 20
	}

	private KeyCode Internal_keyCode
	{
		 get { } //Length: 80
	}

	internal bool isDirectManipulationDevice
	{
		 get { } //Length: 52
	}

	public bool isKey
	{
		 get { } //Length: 28
	}

	public bool isMouse
	{
		 get { } //Length: 60
	}

	public bool isScrollWheel
	{
		 get { } //Length: 24
	}

	public KeyCode keyCode
	{
		 get { } //Length: 164
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 80
	}

	public Vector2 mousePosition
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	public bool numeric
	{
		 get { } //Length: 20
	}

	public PenStatus penStatus
	{
		 get { } //Length: 80
	}

	public PointerType pointerType
	{
		 get { } //Length: 80
	}

	public float pressure
	{
		 get { } //Length: 80
	}

	public EventType rawType
	{
		 get { } //Length: 80
	}

	public bool shift
	{
		 get { } //Length: 20
	}

	public Vector2 tilt
	{
		 get { } //Length: 96
	}

	public float twist
	{
		 get { } //Length: 80
	}

	public EventType type
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public Event() { }

	public Event(int displayIndex) { }

	internal void CopyFrom(Event e) { }

	internal void CopyFromPtr(nint ptr) { }

	private static void CopyFromPtr_Injected(nint _unity_self, nint ptr) { }

	public override bool Equals(object obj) { }

	protected override void Finalize() { }

	public bool get_alt() { }

	public int get_button() { }

	private static int get_button_Injected(nint _unity_self) { }

	public bool get_capsLock() { }

	public char get_character() { }

	private static char get_character_Injected(nint _unity_self) { }

	public int get_clickCount() { }

	private static int get_clickCount_Injected(nint _unity_self) { }

	public bool get_command() { }

	public string get_commandName() { }

	private static void get_commandName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	public bool get_control() { }

	public static Event get_current() { }

	public Vector2 get_delta() { }

	private static void get_delta_Injected(nint _unity_self, out Vector2 ret) { }

	public int get_displayIndex() { }

	private static int get_displayIndex_Injected(nint _unity_self) { }

	public bool get_functionKey() { }

	private KeyCode get_Internal_keyCode() { }

	private static KeyCode get_Internal_keyCode_Injected(nint _unity_self) { }

	internal bool get_isDirectManipulationDevice() { }

	public bool get_isKey() { }

	public bool get_isMouse() { }

	public bool get_isScrollWheel() { }

	public KeyCode get_keyCode() { }

	public EventModifiers get_modifiers() { }

	private static EventModifiers get_modifiers_Injected(nint _unity_self) { }

	public Vector2 get_mousePosition() { }

	private static void get_mousePosition_Injected(nint _unity_self, out Vector2 ret) { }

	public bool get_numeric() { }

	public PenStatus get_penStatus() { }

	private static PenStatus get_penStatus_Injected(nint _unity_self) { }

	public PointerType get_pointerType() { }

	private static PointerType get_pointerType_Injected(nint _unity_self) { }

	public float get_pressure() { }

	private static float get_pressure_Injected(nint _unity_self) { }

	public EventType get_rawType() { }

	private static EventType get_rawType_Injected(nint _unity_self) { }

	public bool get_shift() { }

	public Vector2 get_tilt() { }

	private static void get_tilt_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_twist() { }

	private static float get_twist_Injected(nint _unity_self) { }

	public EventType get_type() { }

	private static EventType get_type_Injected(nint _unity_self) { }

	internal static int GetDoubleClickTime() { }

	internal static void GetEventAtIndex(int index, Event outEvent) { }

	private static void GetEventAtIndex_Injected(int index, nint outEvent) { }

	public static int GetEventCount() { }

	public override int GetHashCode() { }

	public EventType GetTypeForControl(int controlID) { }

	private static EventType GetTypeForControl_Injected(nint _unity_self, int controlID) { }

	private static nint Internal_Create(int displayIndex) { }

	private static void Internal_Destroy(nint ptr) { }

	internal static void Internal_MakeMasterEventCurrent(int displayIndex) { }

	private static void Internal_SetNativeEvent(nint ptr) { }

	private void Internal_Use() { }

	private static void Internal_Use_Injected(nint _unity_self) { }

	public static bool PopEvent(Event outEvent) { }

	private static bool PopEvent_Injected(nint outEvent) { }

	public void set_commandName(string value) { }

	private static void set_commandName_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public static void set_current(Event value) { }

	public void set_delta(Vector2 value) { }

	private static void set_delta_Injected(nint _unity_self, in Vector2 value) { }

	public void set_displayIndex(int value) { }

	private static void set_displayIndex_Injected(nint _unity_self, int value) { }

	public void set_mousePosition(Vector2 value) { }

	private static void set_mousePosition_Injected(nint _unity_self, in Vector2 value) { }

	public void set_type(EventType value) { }

	private static void set_type_Injected(nint _unity_self, EventType value) { }

	public override string ToString() { }

	public void Use() { }

}

