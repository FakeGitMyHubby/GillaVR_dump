namespace UnityEngine.XR;

public static class InputTracking
{
	private static Action<XRNodeState> trackingAcquired; //Field offset: 0x0
	private static Action<XRNodeState> trackingLost; //Field offset: 0x8
	private static Action<XRNodeState> nodeAdded; //Field offset: 0x10
	private static Action<XRNodeState> nodeRemoved; //Field offset: 0x18

	internal static ulong GetDeviceIdAtXRNode(XRNode node) { }

	private static void InvokeTrackingEvent(TrackingStateEventType eventType, XRNode nodeType, long uniqueID, bool tracked) { }

}

