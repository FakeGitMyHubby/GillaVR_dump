namespace UnityEngine;

public class Input
{
	private static bool <simulateTouchEnabled>k__BackingField; //Field offset: 0x0

	public static bool anyKey
	{
		 get { } //Length: 40
	}

	public static Vector2 compositionCursorPos
	{
		 get { } //Length: 68
		 set { } //Length: 64
	}

	public static string compositionString
	{
		 get { } //Length: 244
	}

	public static IMECompositionMode imeCompositionMode
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static Vector3 mousePosition
	{
		 get { } //Length: 76
	}

	public static bool mousePresent
	{
		 get { } //Length: 108
	}

	public static Vector2 mouseScrollDelta
	{
		 get { } //Length: 68
	}

	internal static bool simulateTouchEnabled
	{
		 get { } //Length: 72
	}

	public static int touchCount
	{
		 get { } //Length: 40
	}

	public static bool touchSupported
	{
		 get { } //Length: 108
	}

	public static void ClearLastPenContactEvent() { }

	public static bool get_anyKey() { }

	public static Vector2 get_compositionCursorPos() { }

	private static void get_compositionCursorPos_Injected(out Vector2 ret) { }

	public static string get_compositionString() { }

	private static void get_compositionString_Injected(out ManagedSpanWrapper ret) { }

	public static IMECompositionMode get_imeCompositionMode() { }

	public static Vector3 get_mousePosition() { }

	private static void get_mousePosition_Injected(out Vector3 ret) { }

	public static bool get_mousePresent() { }

	public static Vector2 get_mouseScrollDelta() { }

	private static void get_mouseScrollDelta_Injected(out Vector2 ret) { }

	internal static bool get_simulateTouchEnabled() { }

	public static int get_touchCount() { }

	public static bool get_touchSupported() { }

	public static float GetAxis(string axisName) { }

	public static float GetAxisRaw(string axisName) { }

	public static bool GetButtonDown(string buttonName) { }

	public static bool GetKey(KeyCode key) { }

	public static bool GetKeyDown(KeyCode key) { }

	private static bool GetKeyDownInt(KeyCode key) { }

	private static bool GetKeyInt(KeyCode key) { }

	public static PenData GetLastPenContactEvent() { }

	private static void GetLastPenContactEvent_Injected(out PenData ret) { }

	public static bool GetMouseButton(int button) { }

	public static bool GetMouseButtonDown(int button) { }

	public static bool GetMouseButtonUp(int button) { }

	private static bool GetMousePresentInternal() { }

	public static Touch GetTouch(int index) { }

	private static void GetTouch_Injected(int index, out Touch ret) { }

	private static bool GetTouchSupportedInternal() { }

	public static void set_compositionCursorPos(Vector2 value) { }

	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	public static void set_imeCompositionMode(IMECompositionMode value) { }

}

