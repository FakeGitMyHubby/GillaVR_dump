namespace UnityEngine.UIElements;

public static class PointerCaptureHelper
{

	internal static void ActivateCompatibilityMouseEvents(IPanel panel, int pointerId) { }

	public static void CapturePointer(IEventHandler handler, int pointerId) { }

	public static IEventHandler GetCapturingElement(IPanel panel, int pointerId) { }

	private static PointerDispatchState GetStateFor(IEventHandler handler) { }

	public static bool HasPointerCapture(IEventHandler handler, int pointerId) { }

	internal static void PreventCompatibilityMouseEvents(IPanel panel, int pointerId) { }

	internal static void ProcessPointerCapture(IPanel panel, int pointerId) { }

	public static void ReleasePointer(IEventHandler handler, int pointerId) { }

	public static void ReleasePointer(IPanel panel, int pointerId) { }

	internal static bool ShouldSendCompatibilityMouseEvents(IPanel panel, IPointerEvent evt) { }

}

