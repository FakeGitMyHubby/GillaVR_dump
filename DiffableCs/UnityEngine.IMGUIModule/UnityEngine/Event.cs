namespace UnityEngine;

[NativeHeader("Modules/IMGUI/Event.bindings.h")]
[StaticAccessor("GUIEvent", 2)]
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

	[NativeProperty("button", False, 1)]
	public int button
	{
		 get { } //Length: 80
	}

	public bool capsLock
	{
		 get { } //Length: 20
	}

	[NativeProperty("character", False, 1)]
	public char character
	{
		 get { } //Length: 80
	}

	[NativeProperty("clickCount", False, 1)]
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
		[FreeFunction("GUIEvent::GetCommandName", HasExplicitThis = True)]
		 get { } //Length: 304
		[FreeFunction("GUIEvent::SetCommandName", HasExplicitThis = True)]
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

	[NativeProperty("delta", False, 1)]
	public Vector2 delta
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	[NativeProperty("displayIndex", False, 1)]
	public int displayIndex
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public bool functionKey
	{
		 get { } //Length: 20
	}

	[NativeProperty("keycode", False, 1)]
	private KeyCode Internal_keyCode
	{
		 get { } //Length: 80
	}

	internal bool isDirectManipulationDevice
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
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

	[NativeProperty("modifiers", False, 1)]
	public EventModifiers modifiers
	{
		 get { } //Length: 80
	}

	[NativeProperty("mousePosition", False, 1)]
	public Vector2 mousePosition
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	public bool numeric
	{
		 get { } //Length: 20
	}

	[NativeProperty("penStatus", False, 1)]
	public PenStatus penStatus
	{
		 get { } //Length: 80
	}

	[NativeProperty("pointerType", False, 1)]
	public PointerType pointerType
	{
		 get { } //Length: 80
	}

	[NativeProperty("pressure", False, 1)]
	public float pressure
	{
		 get { } //Length: 80
	}

	[NativeProperty("type", False, 1)]
	public EventType rawType
	{
		 get { } //Length: 80
	}

	public bool shift
	{
		 get { } //Length: 20
	}

	[NativeProperty("tilt", False, 1)]
	public Vector2 tilt
	{
		 get { } //Length: 96
	}

	[NativeProperty("twist", False, 1)]
	public float twist
	{
		 get { } //Length: 80
	}

	public EventType type
	{
		[FreeFunction("GUIEvent::GetType", HasExplicitThis = True)]
		 get { } //Length: 80
		[FreeFunction("GUIEvent::SetType", HasExplicitThis = True)]
		 set { } //Length: 88
	}

	public Event() { }

	public Event(int displayIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void CopyFrom(Event e) { }

	[FreeFunction("GUIEvent::CopyFromPtr", IsThreadSafe = True, HasExplicitThis = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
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

	[FreeFunction("GUIEvent::GetCommandName", HasExplicitThis = True)]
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

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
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

	[FreeFunction("GUIEvent::GetType", HasExplicitThis = True)]
	public EventType get_type() { }

	private static EventType get_type_Injected(nint _unity_self) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.InputForUIModule"})]
	internal static int GetDoubleClickTime() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.InputForUIModule"})]
	internal static void GetEventAtIndex(int index, Event outEvent) { }

	private static void GetEventAtIndex_Injected(int index, nint outEvent) { }

	public static int GetEventCount() { }

	public override int GetHashCode() { }

	[FreeFunction("GUIEvent::GetTypeForControl", HasExplicitThis = True)]
	public EventType GetTypeForControl(int controlID) { }

	private static EventType GetTypeForControl_Injected(nint _unity_self, int controlID) { }

	[FreeFunction("GUIEvent::Internal_Create", IsThreadSafe = True)]
	private static nint Internal_Create(int displayIndex) { }

	[FreeFunction("GUIEvent::Internal_Destroy", IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

	[RequiredByNativeCode]
	internal static void Internal_MakeMasterEventCurrent(int displayIndex) { }

	private static void Internal_SetNativeEvent(nint ptr) { }

	[NativeMethod("Use")]
	private void Internal_Use() { }

	private static void Internal_Use_Injected(nint _unity_self) { }

	public static bool PopEvent(Event outEvent) { }

	private static bool PopEvent_Injected(nint outEvent) { }

	[FreeFunction("GUIEvent::SetCommandName", HasExplicitThis = True)]
	public void set_commandName(string value) { }

	private static void set_commandName_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public static void set_current(Event value) { }

	public void set_delta(Vector2 value) { }

	private static void set_delta_Injected(nint _unity_self, in Vector2 value) { }

	public void set_displayIndex(int value) { }

	private static void set_displayIndex_Injected(nint _unity_self, int value) { }

	public void set_mousePosition(Vector2 value) { }

	private static void set_mousePosition_Injected(nint _unity_self, in Vector2 value) { }

	[FreeFunction("GUIEvent::SetType", HasExplicitThis = True)]
	public void set_type(EventType value) { }

	private static void set_type_Injected(nint _unity_self, EventType value) { }

	public override string ToString() { }

	public void Use() { }

}

