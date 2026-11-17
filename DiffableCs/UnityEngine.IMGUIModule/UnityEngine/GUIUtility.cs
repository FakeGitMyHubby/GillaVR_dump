namespace UnityEngine;

[NativeHeader("Runtime/Camera/RenderLayers/GUITexture.h")]
[NativeHeader("Runtime/Utilities/CopyPaste.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
[NativeHeader("Runtime/Input/InputBindings.h")]
[NativeHeader("Modules/IMGUI/GUIManager.h")]
[NativeHeader("Modules/IMGUI/GUIUtility.h")]
public class GUIUtility
{
	internal static int s_ControlCount; //Field offset: 0x0
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int s_SkinMode; //Field offset: 0x4
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static EntityId s_OriginalID; //Field offset: 0x8
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action takeCapture; //Field offset: 0x10
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action releaseCapture; //Field offset: 0x18
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Func<Exception, bool> endContainerGUIFromException; //Field offset: 0x20
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action guiChanged; //Field offset: 0x28
	[CompilerGenerated]
	private static bool <guiIsExiting>k__BackingField; //Field offset: 0x30
	internal static Func<bool> s_HasCurrentWindowKeyFocusFunc; //Field offset: 0x38
	[CompilerGenerated]
	private static bool <isUITK>k__BackingField; //Field offset: 0x40

	[StaticAccessor("InputBindings", 2)]
	internal static Vector2 compositionCursorPos
	{
		 set { } //Length: 64
	}

	[StaticAccessor("InputBindings", 2)]
	internal static string compositionString
	{
		 get { } //Length: 244
	}

	[NativeProperty("GetGUIState().m_OnGUIDepth", True, 1)]
	internal static int guiDepth
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		 get { } //Length: 40
	}

	internal static bool guiIsExiting
	{
		[CompilerGenerated]
		 set { } //Length: 80
	}

	public static int hotControl
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	[StaticAccessor("InputBindings", 2)]
	internal static IMECompositionMode imeCompositionMode
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		 set { } //Length: 60
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool isUITK
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 80
	}

	public static int keyboardControl
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	[NativeProperty("GetGUIState().m_CanvasGUIState.m_IsMouseUsed", True, 1)]
	internal static bool mouseUsed
	{
		 set { } //Length: 60
	}

	[NativeProperty("GetGUIState().m_PixelsPerPoint", True, 1)]
	internal static float pixelsPerPoint
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 40
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		 set { } //Length: 56
	}

	public static string systemCopyBuffer
	{
		[FreeFunction("GetCopyBuffer")]
		 get { } //Length: 244
		[FreeFunction("SetCopyBuffer")]
		 set { } //Length: 464
	}

	[StaticAccessor("GetInputManager()", 0)]
	internal static bool textFieldInput
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainer(ObjectGUIState objectGUIState) { }

	private static void BeginContainer_Injected(nint objectGUIState) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainerFromOwner(ScriptableObject owner) { }

	private static void BeginContainerFromOwner_Injected(nint owner) { }

	[RequiredByNativeCode]
	internal static void BeginGUI(int skinMode, EntityId entityId, int useGUILayout) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int CheckForTabEvent(Event evt) { }

	private static int CheckForTabEvent_Injected(nint evt) { }

	internal static void CheckOnGUI() { }

	[RequiredByNativeCode]
	internal static void DestroyGUI(EntityId entityId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void EndContainer() { }

	[RequiredByNativeCode]
	internal static bool EndContainerGUIFromException(Exception exception) { }

	[RequiredByNativeCode]
	internal static void EndGUI(int layoutType) { }

	[RequiredByNativeCode]
	internal static bool EndGUIFromException(Exception exception) { }

	public static void ExitGUI() { }

	internal static string get_compositionString() { }

	private static void get_compositionString_Injected(out ManagedSpanWrapper ret) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int get_guiDepth() { }

	public static int get_hotControl() { }

	[CompilerGenerated]
	internal static bool get_isUITK() { }

	public static int get_keyboardControl() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal static float get_pixelsPerPoint() { }

	[FreeFunction("GetCopyBuffer")]
	public static string get_systemCopyBuffer() { }

	private static void get_systemCopyBuffer_Injected(out ManagedSpanWrapper ret) { }

	internal static bool get_textFieldInput() { }

	public static int GetControlID(int hint, FocusType focus) { }

	public static int GetControlID(int hint, FocusType focusType, Rect rect) { }

	public static int GetControlID(FocusType focus) { }

	internal static GUISkin GetDefaultSkin() { }

	public static object GetStateObject(Type t, int controlID) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool HasFocusableControls() { }

	internal static bool HasKeyFocus(int controlID) { }

	internal static bool HitTest(Rect rect, Vector2 point, int offset) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice) { }

	internal static bool HitTest(Rect rect, Event evt) { }

	[NativeMethod("EndContainer")]
	internal static void Internal_EndContainer() { }

	private static void Internal_ExitGUI() { }

	[FreeFunction("GetGUIState().GetControlID")]
	private static int Internal_GetControlID(int hint, FocusType focusType, Rect rect) { }

	private static int Internal_GetControlID_Injected(int hint, FocusType focusType, in Rect rect) { }

	private static object Internal_GetDefaultSkin(int skinMode) { }

	private static int Internal_GetHotControl() { }

	private static int Internal_GetKeyboardControl() { }

	private static void Internal_SetHotControl(int value) { }

	private static void Internal_SetKeyboardControl(int value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool IsExitGUIException(Exception exception) { }

	[RequiredByNativeCode]
	private static void MarkGUIChanged() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool OwnsId(int id) { }

	[RequiredByNativeCode]
	internal static void RemoveCapture() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void ResetGlobalState() { }

	internal static void set_compositionCursorPos(Vector2 value) { }

	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	[CompilerGenerated]
	internal static void set_guiIsExiting(bool value) { }

	public static void set_hotControl(int value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_imeCompositionMode(IMECompositionMode value) { }

	[CompilerGenerated]
	internal static void set_isUITK(bool value) { }

	public static void set_keyboardControl(int value) { }

	internal static void set_mouseUsed(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_pixelsPerPoint(float value) { }

	[FreeFunction("SetCopyBuffer")]
	public static void set_systemCopyBuffer(string value) { }

	private static void set_systemCopyBuffer_Injected(ref ManagedSpanWrapper value) { }

	internal static void set_textFieldInput(bool value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void SetKeyboardControlToFirstControlId() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void SetKeyboardControlToLastControlId() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ShouldRethrowException(Exception exception) { }

	[RequiredByNativeCode]
	internal static void TakeCapture() { }

	internal static void WarnOnGUI() { }

}

