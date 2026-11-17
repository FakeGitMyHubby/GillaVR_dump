namespace UnityEngine;

[NativeHeader("Runtime/Input/InputBindings.h")]
public class Input
{
	[CompilerGenerated]
	private static bool <simulateTouchEnabled>k__BackingField; //Field offset: 0x0

	[NativeMethod(ThrowsException = True)]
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

	[NativeMethod(ThrowsException = True)]
	public static Vector3 mousePosition
	{
		 get { } //Length: 76
	}

	public static bool mousePresent
	{
		 get { } //Length: 108
	}

	[NativeMethod(ThrowsException = True)]
	public static Vector2 mouseScrollDelta
	{
		 get { } //Length: 68
	}

	internal static bool simulateTouchEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 72
	}

	public static int touchCount
	{
		[FreeFunction("GetTouchCount")]
		 get { } //Length: 40
	}

	public static bool touchSupported
	{
		 get { } //Length: 108
	}

	[NativeMethod(ThrowsException = True)]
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

	[CompilerGenerated]
	internal static bool get_simulateTouchEnabled() { }

	[FreeFunction("GetTouchCount")]
	public static int get_touchCount() { }

	public static bool get_touchSupported() { }

	public static float GetAxis(string axisName) { }

	public static float GetAxisRaw(string axisName) { }

	public static bool GetButtonDown(string buttonName) { }

	public static bool GetKey(KeyCode key) { }

	public static bool GetKeyDown(KeyCode key) { }

	[NativeMethod(ThrowsException = True)]
	private static bool GetKeyDownInt(KeyCode key) { }

	[NativeMethod(ThrowsException = True)]
	private static bool GetKeyInt(KeyCode key) { }

	[NativeMethod(ThrowsException = True)]
	public static PenData GetLastPenContactEvent() { }

	private static void GetLastPenContactEvent_Injected(out PenData ret) { }

	[NativeMethod(ThrowsException = True)]
	public static bool GetMouseButton(int button) { }

	[NativeMethod(ThrowsException = True)]
	public static bool GetMouseButtonDown(int button) { }

	[NativeMethod(ThrowsException = True)]
	public static bool GetMouseButtonUp(int button) { }

	[FreeFunction("GetMousePresent")]
	private static bool GetMousePresentInternal() { }

	[NativeMethod(ThrowsException = True)]
	public static Touch GetTouch(int index) { }

	private static void GetTouch_Injected(int index, out Touch ret) { }

	[FreeFunction("IsTouchSupported")]
	private static bool GetTouchSupportedInternal() { }

	public static void set_compositionCursorPos(Vector2 value) { }

	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	public static void set_imeCompositionMode(IMECompositionMode value) { }

}

