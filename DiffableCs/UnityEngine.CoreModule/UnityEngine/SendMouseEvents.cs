namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.InputModule"})]
internal class SendMouseEvents
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(TouchScreenKeyboard touchScreenKeyboard) { }

	}

	private static bool s_MouseUsed; //Field offset: 0x0
	private static readonly HitInfo[] m_LastHit; //Field offset: 0x8
	private static readonly HitInfo[] m_MouseDownHit; //Field offset: 0x10
	private static readonly HitInfo[] m_CurrentHit; //Field offset: 0x18
	private static Camera[] m_Cameras; //Field offset: 0x20
	public static Func<KeyValuePair<int, Vector2>> s_GetMouseState; //Field offset: 0x28
	private static Vector2 s_MousePosition; //Field offset: 0x30
	private static bool s_MouseButtonPressedThisFrame; //Field offset: 0x38
	private static bool s_MouseButtonIsPressed; //Field offset: 0x39

	private static SendMouseEvents() { }

	[RequiredByNativeCode]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.InputModule"})]
	internal static void DoSendMouseEvents(int skipRTCameras) { }

	private static void SendEvents(int i, HitInfo hit) { }

	[RequiredByNativeCode]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.InputModule"})]
	internal static void SetMouse(bool pressed, bool pressedThisFrame, float positionX, float positionY) { }

	[RequiredByNativeCode]
	private static void SetMouseMoved() { }

	private static void UpdateMouse() { }

}

