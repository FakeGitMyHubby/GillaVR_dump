namespace UnityEngine.XR.OpenXR.NativeTypes;

public static class PollEventRouter
{
	private static readonly HashSet<XrPollEventCallback> s_SubscribersToAllEvents; //Field offset: 0x0
	private static readonly Dictionary<XrStructureType, HashSet<XrPollEventCallback>> s_TypedEventSubscribers; //Field offset: 0x8
	private static readonly nint s_XrPollEventCallback; //Field offset: 0x10

	private static int numSubscribersToEventReceived
	{
		 get { } //Length: 152
	}

	private static PollEventRouter() { }

	private static void ClearAllState(OpenXRLoaderBase _) { }

	private static int get_numSubscribersToEventReceived() { }

	private static void Internal_RegisterPollEventCallback(nint callback) { }

	private static void Internal_UnregisterPollEventCallback() { }

	[MonoPInvokeCallback(typeof(XrPollEventCallback))]
	private static void OnXrPollEvent(XrEventDataBaseHeader* eventData) { }

	private static void RegisterNativeCallback() { }

	public static bool TrySubscribeToAllEvents(XrPollEventCallback callback) { }

	public static bool TrySubscribeToEventType(XrStructureType eventType, XrPollEventCallback callback) { }

	public static bool TryUnsubscribeFromAllEvents(XrPollEventCallback callback) { }

	public static bool TryUnsubscribeFromEventType(XrStructureType eventType, XrPollEventCallback callback) { }

	private static void UnregisterNativeCallback() { }

}

