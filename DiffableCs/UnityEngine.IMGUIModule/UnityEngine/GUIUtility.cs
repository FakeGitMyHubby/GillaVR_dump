namespace UnityEngine;

public class GUIUtility
{
	internal static int s_ControlCount; //Field offset: 0x0
	internal static int s_SkinMode; //Field offset: 0x4
	internal static EntityId s_OriginalID; //Field offset: 0x8
	internal static Action takeCapture; //Field offset: 0x10
	internal static Action releaseCapture; //Field offset: 0x18
	internal static Func<Exception, bool> endContainerGUIFromException; //Field offset: 0x20
	internal static Action guiChanged; //Field offset: 0x28
	private static bool <guiIsExiting>k__BackingField; //Field offset: 0x30
	internal static Func<bool> s_HasCurrentWindowKeyFocusFunc; //Field offset: 0x38
	private static bool <isUITK>k__BackingField; //Field offset: 0x40

	internal static Vector2 compositionCursorPos
	{
		 set { } //Length: 64
	}

	internal static string compositionString
	{
		 get { } //Length: 244
	}

	internal static int guiDepth
	{
		 get { } //Length: 40
	}

	internal static bool guiIsExiting
	{
		 set { } //Length: 80
	}

	public static int hotControl
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	internal static IMECompositionMode imeCompositionMode
	{
		 set { } //Length: 60
	}

	internal static bool isUITK
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public static int keyboardControl
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	internal static bool mouseUsed
	{
		 set { } //Length: 60
	}

	internal static float pixelsPerPoint
	{
		 get { } //Length: 40
		 set { } //Length: 56
	}

	public static string systemCopyBuffer
	{
		 get { } //Length: 244
		 set { } //Length: 464
	}

	internal static bool textFieldInput
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	internal static void BeginContainer(ObjectGUIState objectGUIState) { }

	private static void BeginContainer_Injected(nint objectGUIState) { }

	internal static void BeginContainerFromOwner(ScriptableObject owner) { }

	private static void BeginContainerFromOwner_Injected(nint owner) { }

	internal static void BeginGUI(int skinMode, EntityId entityId, int useGUILayout) { }

	internal static int CheckForTabEvent(Event evt) { }

	private static int CheckForTabEvent_Injected(nint evt) { }

	internal static void CheckOnGUI() { }

	internal static void DestroyGUI(EntityId entityId) { }

	internal static void EndContainer() { }

	internal static bool EndContainerGUIFromException(Exception exception) { }

	internal static void EndGUI(int layoutType) { }

	internal static bool EndGUIFromException(Exception exception) { }

	public static void ExitGUI() { }

	internal static string get_compositionString() { }

	private static void get_compositionString_Injected(out ManagedSpanWrapper ret) { }

	internal static int get_guiDepth() { }

	public static int get_hotControl() { }

	internal static bool get_isUITK() { }

	public static int get_keyboardControl() { }

	internal static float get_pixelsPerPoint() { }

	public static string get_systemCopyBuffer() { }

	private static void get_systemCopyBuffer_Injected(out ManagedSpanWrapper ret) { }

	internal static bool get_textFieldInput() { }

	public static int GetControlID(int hint, FocusType focus) { }

	public static int GetControlID(int hint, FocusType focusType, Rect rect) { }

	public static int GetControlID(FocusType focus) { }

	internal static GUISkin GetDefaultSkin() { }

	public static object GetStateObject(Type t, int controlID) { }

	internal static bool HasFocusableControls() { }

	internal static bool HasKeyFocus(int controlID) { }

	internal static bool HitTest(Rect rect, Vector2 point, int offset) { }

	internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice) { }

	internal static bool HitTest(Rect rect, Event evt) { }

	internal static void Internal_EndContainer() { }

	private static void Internal_ExitGUI() { }

	private static int Internal_GetControlID(int hint, FocusType focusType, Rect rect) { }

	private static int Internal_GetControlID_Injected(int hint, FocusType focusType, in Rect rect) { }

	private static object Internal_GetDefaultSkin(int skinMode) { }

	private static int Internal_GetHotControl() { }

	private static int Internal_GetKeyboardControl() { }

	private static void Internal_SetHotControl(int value) { }

	private static void Internal_SetKeyboardControl(int value) { }

	internal static bool IsExitGUIException(Exception exception) { }

	private static void MarkGUIChanged() { }

	internal static bool OwnsId(int id) { }

	internal static void RemoveCapture() { }

	internal static void ResetGlobalState() { }

	internal static void set_compositionCursorPos(Vector2 value) { }

	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	internal static void set_guiIsExiting(bool value) { }

	public static void set_hotControl(int value) { }

	internal static void set_imeCompositionMode(IMECompositionMode value) { }

	internal static void set_isUITK(bool value) { }

	public static void set_keyboardControl(int value) { }

	internal static void set_mouseUsed(bool value) { }

	internal static void set_pixelsPerPoint(float value) { }

	public static void set_systemCopyBuffer(string value) { }

	private static void set_systemCopyBuffer_Injected(ref ManagedSpanWrapper value) { }

	internal static void set_textFieldInput(bool value) { }

	internal static void SetKeyboardControlToFirstControlId() { }

	internal static void SetKeyboardControlToLastControlId() { }

	internal static bool ShouldRethrowException(Exception exception) { }

	internal static void TakeCapture() { }

	internal static void WarnOnGUI() { }

}

